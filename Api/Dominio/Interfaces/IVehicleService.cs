using MinimalApi.Domain.Entities;
using MinimalApi.DTOs;

namespace MinimalApi.Domain.Interfaces;

public interface IVehicleService
{
    List<Vehicle> GetAllVehicles(int? pagina = 1, string? nome = null, string? marca = null);
    Vehicle? GetVehicleById(int id);
    void SaveVehicle(Vehicle vehicle);
    void UpdateVehicle(Vehicle vehicle);
    void DeleteVehicle(Vehicle vehicle);
}