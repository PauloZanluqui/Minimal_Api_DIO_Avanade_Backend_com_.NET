using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Interfaces;
using MinimalApi.DTOs;
using MinimalApi.Infrastructure.Database;

namespace MinimalApi.Domain.Services;

public class VehicleService : IVehicleService
{
    private readonly Context _context;
    public VehicleService(Context context)
    {
        _context = context;
    }

    public List<Vehicle> GetAllVehicles(int? pagina = 1, string? nome = null, string? marca = null)
    {
        var query = _context.Veiculos.AsQueryable();

        if (!string.IsNullOrEmpty(nome))
            query = query.Where(v => v.Nome.ToLower().Contains(nome.ToLower()));

        if (!string.IsNullOrEmpty(marca))
            query = query.Where(v => v.Marca.ToLower().Contains(marca.ToLower()));

        int pageSize = 10;

        if (pagina != null)
            query = query.Skip((pagina.Value - 1) * pageSize).Take(pageSize);

        return query.ToList();
    }

    public Vehicle GetVehicleById(int id)
    {
        return _context.Veiculos.Find(id) ?? throw new Exception("Veículo não encontrado");
    }

    public void SaveVehicle(Vehicle vehicle)
    {
        _context.Veiculos.Add(vehicle);
        _context.SaveChanges();
    }

    public void UpdateVehicle(Vehicle vehicle)
    {
        _context.Veiculos.Update(vehicle);
        _context.SaveChanges();
    }

    public void DeleteVehicle(Vehicle vehicle)
    {
        _context.Veiculos.Remove(vehicle);
        _context.SaveChanges();
    }
}
