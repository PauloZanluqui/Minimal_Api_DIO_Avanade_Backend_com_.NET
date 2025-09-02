using MinimalApi.Domain.Entities;
using MinimalApi.Domain.Interfaces;
using MinimalApi.DTOs;

namespace Test.Mocks;

public class AdministratorServiceMock : IAdministratorService
{
    private static List<Administrator> Administratores = new List<Administrator>(){
        new Administrator{
            Id = 1,
            Email = "adm@teste.com",
            Senha = "123456",
            Perfil = "Adm"
        },
        new Administrator{
            Id = 2,
            Email = "editor@teste.com",
            Senha = "123456",
            Perfil = "Editor"
        }
    };

    public Administrator GetAdministratorById(int id)
    {
        return Administratores.Find(a => a.Id == id) ?? throw new Exception("Administrador não encontrado");
    }

    public Administrator SaveAdministrator(Administrator Administrator)
    {
        Administrator.Id = Administratores.Count() + 1;
        Administratores.Add(Administrator);

        return Administrator;
    }

    public Administrator? Login(LoginDTO loginDTO)
    {
        return Administratores.Find(a => a.Email == loginDTO.Email && a.Senha == loginDTO.Senha);
    }

    public List<Administrator> GetAllAdministrators(int? pagina)
    {
        return Administratores;
    }
}