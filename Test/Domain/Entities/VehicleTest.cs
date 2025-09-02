using MinimalApi.Domain.Entities;

namespace Test.Domain.Entities;

[TestClass]
public class VehicleTest
{
    [TestMethod]
    public void TestGetSetProperties()
    {
        // Arrange
        var vehicle = new Vehicle();

        // Act
        vehicle.Id = 1;
        vehicle.Nome = "Carro";
        vehicle.Marca = "MarcaX";
        vehicle.Ano = 2020;

        // Assert
        Assert.AreEqual(1, vehicle.Id);
        Assert.AreEqual("Carro", vehicle.Nome);
        Assert.AreEqual("MarcaX", vehicle.Marca);
        Assert.AreEqual(2020, vehicle.Ano);
    }
}