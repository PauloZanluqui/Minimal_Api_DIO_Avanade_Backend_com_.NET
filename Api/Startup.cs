using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MinimalApi;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Enums;
using MinimalApi.Domain.Interfaces;
using MinimalApi.Domain.Services;
using MinimalApi.Domain.ViewModels;
using MinimalApi.DTOs;
using MinimalApi.Infrastructure.Database;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
        key = Configuration.GetSection("Jwt").ToString() ?? "12345678901234"; // chave padrão caso não encontre no appsettings
    }

    private string key = string.Empty;

    public IConfiguration Configuration { get; set; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddAuthentication(option =>
        {
            option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(option =>
        {
            option.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateLifetime = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                ValidateAudience = false,
                ValidateIssuer = false,
            };
        });

        services.AddAuthorization();

        services.AddScoped<IAdministratorService, AdministratorService>();
        services.AddScoped<IVehicleService, VehicleService>();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT Authorization header using the Bearer scheme."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
            });
        });

        services.AddDbContext<Context>(options =>
        {
            options.UseMySql(Configuration.GetConnectionString("MySql"),
            ServerVersion.AutoDetect(Configuration.GetConnectionString("MySql")));
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            #region Home
            endpoints.MapGet("/", () => Results.Json(new HomeVM())).AllowAnonymous().WithTags("Home");
            #endregion

            #region Administrator

            string GerarTokenJwt(Administrator administrator)
            {
                if (string.IsNullOrEmpty(key)) return string.Empty;

                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var claims = new List<Claim>()
                {
                    new Claim("Email", administrator.Email),
                    new Claim("Perfil", administrator.Perfil),
                    new Claim(ClaimTypes.Role, administrator.Perfil)
                };

                var token = new JwtSecurityToken(
                    claims: claims,
                    expires: DateTime.Now.AddHours(2),
                    signingCredentials: credentials
                );

                return new JwtSecurityTokenHandler().WriteToken(token);
            }

            ValidationErrorsVM ValidateAdminstratorDTO(AdminstratorDTO adminstratorDTO)
            {
                var validacao = new ValidationErrorsVM
                {
                    Messages = new List<string>()
                };

                if (string.IsNullOrEmpty(adminstratorDTO.Email))
                    validacao.Messages.Add("O campo Email é obrigatório.");

                if (string.IsNullOrEmpty(adminstratorDTO.Senha))
                    validacao.Messages.Add("O campo Senha é obrigatório.");

                if (adminstratorDTO.Perfil == null)
                    validacao.Messages.Add("O campo Perfil é obrigatório.");

                return validacao;
            }

            endpoints.MapPost("/administrators/login", ([FromBody] LoginDTO loginDTO, IAdministratorService administratorService) =>
            {
                var administrator = administratorService.Login(loginDTO);

                if (administrator != null)
                {
                    string token = GerarTokenJwt(administrator);
                    return Results.Ok(new AdmLoggedVM { Email = administrator.Email, Perfil = administrator.Perfil, Token = token });
                }
                else
                {
                    return Results.Unauthorized();
                }
            }).AllowAnonymous().WithTags("Administrators");

            endpoints.MapPost("/administrators", ([FromBody] AdminstratorDTO adminstratorDTO, IAdministratorService administratorService) =>
            {
                var validacao = ValidateAdminstratorDTO(adminstratorDTO);

                if (validacao.Messages.Count > 0)
                    return Results.BadRequest(validacao);

                var administrator = new Administrator
                {
                    Email = adminstratorDTO.Email,
                    Senha = adminstratorDTO.Senha,
                    Perfil = adminstratorDTO.Perfil.ToString() ?? ePerfil.Editor.ToString()
                };

                administratorService.SaveAdministrator(administrator);
                return Results.Created($"/administrators/{administrator.Id}", administrator);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Administrators");

            endpoints.MapGet("/administrators", ([FromQuery] int? pagina, IAdministratorService administratorService) =>
            {
                var admsVM = new List<AdministratorVM>();
                var administrators = administratorService.GetAllAdministrators(pagina);

                administrators.ForEach(adm => admsVM.Add(new AdministratorVM
                {
                    Id = adm.Id,
                    Email = adm.Email,
                    Perfil = adm.Perfil
                }));

                return Results.Ok(admsVM);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Administrators");

            endpoints.MapGet("/administrators/{id}", ([FromRoute] int id, IAdministratorService administratorService) =>
            {
                try
                {
                    var administrator = administratorService.GetAdministratorById(id);
                    var administratorVM = new AdministratorVM
                    {
                        Id = administrator.Id,
                        Email = administrator.Email,
                        Perfil = administrator.Perfil
                    };

                    return Results.Ok(administratorVM);
                }
                catch (Exception ex)
                {
                    return Results.NotFound(new { message = ex.Message });
                }
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Administrators");
            #endregion

            #region Vehicle
            ValidationErrorsVM ValidateVehiclesDTO(VehicleDTO vehicleDTO)
            {
                var validacao = new ValidationErrorsVM
                {
                    Messages = new List<string>()
                };

                if (string.IsNullOrEmpty(vehicleDTO.Nome))
                    validacao.Messages.Add("O campo Nome é obrigatório.");

                if (string.IsNullOrEmpty(vehicleDTO.Marca))
                    validacao.Messages.Add("O campo Marca é obrigatório.");

                if (vehicleDTO.Ano <= 1950)
                    validacao.Messages.Add("O campo Ano deve ser maior que 1950.");

                return validacao;
            }

            endpoints.MapPost("/vehicle", ([FromBody] VehicleDTO vehicleDTO, IVehicleService vehicleService) =>
            {
                var validacao = ValidateVehiclesDTO(vehicleDTO);

                if (validacao.Messages.Count > 0)
                    return Results.BadRequest(validacao);

                var vehicle = new Vehicle
                {
                    Nome = vehicleDTO.Nome,
                    Marca = vehicleDTO.Marca,
                    Ano = vehicleDTO.Ano
                };

                vehicleService.SaveVehicle(vehicle);
                return Results.Created($"/vehicle/{vehicle.Id}", vehicle);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm, Editor" })
            .WithTags("Vehicles");

            endpoints.MapGet("/vehicle", ([FromQuery] int? pagina, string? nome, string? marca, IVehicleService vehicleService) =>
            {
                var vehicles = vehicleService.GetAllVehicles(pagina, nome, marca);
                return Results.Ok(vehicles);
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm, Editor" })
            .WithTags("Vehicles");

            endpoints.MapGet("/vehicle/{id}", ([FromRoute] int id, IVehicleService vehicleService) =>
            {
                try
                {
                    var vehicle = vehicleService.GetVehicleById(id);
                    return Results.Ok(vehicle);
                }
                catch (Exception ex)
                {
                    return Results.NotFound(new { message = ex.Message });
                }
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm, Editor" })
            .WithTags("Vehicles");

            endpoints.MapPut("/vehicle/{id}", ([FromRoute] int id, [FromBody] VehicleDTO vehicleDTO, IVehicleService vehicleService) =>
            {
                var vehicle = vehicleService.GetVehicleById(id);
                if (vehicle == null)
                    return Results.NotFound(new { message = "Veículo não encontrado" });

                var validacao = ValidateVehiclesDTO(vehicleDTO);

                if (validacao.Messages.Count > 0)
                    return Results.BadRequest(validacao);

                try
                {
                    vehicle.Nome = vehicleDTO.Nome;
                    vehicle.Marca = vehicleDTO.Marca;
                    vehicle.Ano = vehicleDTO.Ano;

                    vehicleService.UpdateVehicle(vehicle);
                    return Results.Ok(vehicle);
                }
                catch (Exception ex)
                {
                    return Results.NotFound(new { message = ex.Message });
                }
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Vehicles");

            endpoints.MapDelete("/vehicle/{id}", ([FromRoute] int id, IVehicleService vehicleService) =>
            {
                try
                {
                    var vehicle = vehicleService.GetVehicleById(id);
                    if (vehicle == null)
                        return Results.NotFound(new { message = "Veículo não encontrado" });

                    vehicleService.DeleteVehicle(vehicle);
                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return Results.NotFound(new { message = ex.Message });
                }
            })
            .RequireAuthorization()
            .RequireAuthorization(new AuthorizeAttribute { Roles = "Adm" })
            .WithTags("Vehicles");
            #endregion

        });
    }
}