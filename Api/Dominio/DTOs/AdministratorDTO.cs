using MinimalApi.Domain.Enums;

namespace MinimalApi.DTOs;

public class AdminstratorDTO
{
    public string Email { get; set; } = default!;
    public string Senha { get; set; } = default!;
    public ePerfil? Perfil { get; set; } = default!;
}