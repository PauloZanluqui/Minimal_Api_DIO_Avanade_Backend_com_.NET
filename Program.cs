using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entities;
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
app.MapGet("/", () => Results.Json(new Home())).WithTags("Home");
#endregion

#region Administrator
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
#endregion

#region Vehicle
ValidationErrors ValidateDTO(VehicleDTO vehicleDTO)
{
    var validacao = new ValidationErrors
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
    var validacao = ValidateDTO(vehicleDTO);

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

    var validacao = ValidateDTO(vehicleDTO);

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