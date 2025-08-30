using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Enums;
using MinimalApi.Domain.Interfaces;
using MinimalApi.Domain.Services;
using MinimalApi.Domain.ViewModels;
using MinimalApi.DTOs;
using MinimalApi.Infrastructure.Database;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IAdministratorService, AdministratorService>();
builder.Services.AddScoped<IVehicleService, VehicleService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<Context>(options =>
{
    options.UseMySql(builder.Configuration.GetConnectionString("mysql"),
    ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("mysql")));
});

var app = builder.Build();

#region Home
app.MapGet("/", () => Results.Json(new HomeVM())).WithTags("Home");
#endregion

#region Administrator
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

app.MapPost("/administrators/login", ([FromBody] LoginDTO loginDTO, IAdministratorService administratorService) =>
{
    if (administratorService.Login(loginDTO) != null)
    {
        return Results.Ok("Login com sucesso!");
    }
    else
    {
        return Results.Unauthorized();
    }
}).WithTags("Administrators");

app.MapPost("/administrators", ([FromBody] AdminstratorDTO adminstratorDTO, IAdministratorService administratorService) =>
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
}).WithTags("Administrators");

app.MapGet("/administrators", ([FromQuery] int? pagina, IAdministratorService administratorService) =>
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
}).WithTags("Administrators");

app.MapGet("/administrators/{id}", ([FromRoute] int id, IAdministratorService administratorService) =>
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
}).WithTags("Administrators");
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

app.MapPost("/vehicle", ([FromBody] VehicleDTO vehicleDTO, IVehicleService vehicleService) =>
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
}).WithTags("Vehicles");

app.MapGet("/vehicle", ([FromQuery] int? pagina, string? nome, string? marca, IVehicleService vehicleService) =>
{
    var vehicles = vehicleService.GetAllVehicles(pagina, nome, marca);
    return Results.Ok(vehicles);
}).WithTags("Vehicles");

app.MapGet("/vehicle/{id}", ([FromRoute] int id, IVehicleService vehicleService) =>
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
}).WithTags("Vehicles");

app.MapPut("/vehicle/{id}", ([FromRoute] int id, [FromBody] VehicleDTO vehicleDTO, IVehicleService vehicleService) =>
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
}).WithTags("Vehicles");

app.MapDelete("/vehicle/{id}", ([FromRoute] int id, IVehicleService vehicleService) =>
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
}).WithTags("Vehicles");
#endregion

app.UseSwagger();
app.UseSwaggerUI();

app.Run();