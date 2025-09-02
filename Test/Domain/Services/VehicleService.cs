using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Services;
using MinimalApi.Infrastructure.Database;

namespace Test.Domain.Entities;

[TestClass]
public class VehicleServiceTest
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
    public void TestSavingVehicle()
    {
        // Arrange
        var context = CreateTestContext();
        context.Database.ExecuteSqlRaw("TRUNCATE TABLE Veiculos;");
        var vehicle = new Vehicle()
        {
            Id = 1,
            Nome = "Carro",
            Marca = "MarcaX",
            Ano = 2020
        };

        var vehicleService = new VehicleService(context);

        // Act
        vehicleService.SaveVehicle(vehicle);

        // Assert
        Assert.AreEqual(1, vehicleService.GetAllVehicles(1).Count());
    }
    
    [TestMethod]
    public void TestSavingVehicleAndGetById()
    {
        // Arrange
        var context = CreateTestContext();
        context.Database.ExecuteSqlRaw("TRUNCATE TABLE Veiculos;");
        var vehicle = new Vehicle()
        {
            Id = 1,
            Nome = "Carro",
            Marca = "MarcaX",
            Ano = 2020
        };

        var vehicleService = new VehicleService(context);

        // Act
        vehicleService.SaveVehicle(vehicle);
        var vehicleDatabase = vehicleService.GetVehicleById(vehicle.Id);

        // Assert
        Assert.AreEqual(1, vehicleDatabase.Id);
    }
}