using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Interfaces;
using MinimalApi.DTOs;
using MinimalApi.Infrastructure.Database;

namespace MinimalApi.Domain.Services;

public class AdministratorService : IAdministratorService
{
    private readonly Context _context;
    public AdministratorService(Context context)
    {
        _context = context;
    }

    public Administrator? Login(LoginDTO loginDTO)
    {
       return _context.Administradores.Where(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha).FirstOrDefault();
    }
}
