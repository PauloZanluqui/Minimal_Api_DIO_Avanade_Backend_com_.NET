using Microsoft.EntityFrameworkCore;
using MinimalApi.Domain.Entities;

namespace MinimalApi.Infrastructure.Database;

public class Context : DbContext
{
    private readonly IConfiguration _configuration;
    public Context(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public DbSet<Administrator> Administradores { get; set; } = default!;
    public DbSet<Vehicle> Veiculos { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrator>().HasData(
            new Administrator
            {
                Id = 1,
                Email = "admin@teste.com",
                Senha = "123456",
                Perfil = "Adm"
            }
        );
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        var stringConnection = _configuration.GetConnectionString("MySql")?.ToString();

        if (!string.IsNullOrEmpty(stringConnection))
            optionsBuilder.UseMySql(stringConnection,
            ServerVersion.AutoDetect(stringConnection));
    }
}