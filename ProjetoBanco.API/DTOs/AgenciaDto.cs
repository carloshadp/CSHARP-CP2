namespace ProjetoBanco.API.DTOs;

public class CriarAgenciaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
}

public record AgenciaResponseDto(int Id, string Nome, string Numero, string Cidade);
