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

    public List<Administrator> GetAllAdministrators(int? pagina)
    {
        var query = _context.Administradores.AsQueryable();

        int pageSize = 10;

        if (pagina != null)
            query = query.Skip((pagina.Value - 1) * pageSize).Take(pageSize);

        return query.ToList();
    }

    public Administrator GetAdministratorById(int id)
    {
        return _context.Administradores.Find(id) ?? throw new Exception("Administrador não encontrado");
    }

    public Administrator SaveAdministrator(Administrator administrator)
    {
        _context.Administradores.Add(administrator);
        _context.SaveChanges();
        return administrator;
    }
}
