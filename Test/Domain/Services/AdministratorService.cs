using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Services;
using MinimalApi.Infrastructure.Database;

namespace Test.Domain.Entities;

[TestClass]
public class AdministratorServiceTest
{
    private Context CreateTestContext()
    {
        var assemblyPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var path = Path.GetFullPath(Path.Combine(assemblyPath ?? "", "..", "..", ".."));

        var builder = new ConfigurationBuilder()
            .SetBasePath(path ?? Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables();

        var configuration = builder.Build();

        return new Context(configuration);
    }

    [TestMethod]
    public void TestSavingAdministrator()
    {
        // Arrange
        var context = CreateTestContext();
        context.Database.ExecuteSqlRaw("TRUNCATE TABLE Administradores;");
        var adm = new Administrator()
        {
            Id = 1,
            Email = "teste@teste.com",
            Senha = "teste",
            Perfil = "Adm"
        };

        var administratorService = new AdministratorService(context);

        // Act
        administratorService.SaveAdministrator(adm);

        // Assert
        Assert.AreEqual(1, administratorService.GetAllAdministrators(1).Count());
    }
    
    [TestMethod]
    public void TestSavingAdministratorAndGetById()
    {
        // Arrange
        var context = CreateTestContext();
        context.Database.ExecuteSqlRaw("TRUNCATE TABLE Administradores;");
        var adm = new Administrator()
        {
            Id = 1,
            Email = "teste@teste.com",
            Senha = "teste",
            Perfil = "Adm"
        };

        var administratorService = new AdministratorService(context);

        // Act
        administratorService.SaveAdministrator(adm);
        var admDatabase = administratorService.GetAdministratorById(adm.Id);

        // Assert
        Assert.AreEqual(1, admDatabase.Id);
    }
}