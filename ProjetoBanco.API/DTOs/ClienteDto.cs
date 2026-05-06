namespace ProjetoBanco.API.DTOs;

public class CriarPessoaFisicaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public int AgenciaId { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
}

public class CriarPessoaJuridicaDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public int AgenciaId { get; set; }
    public string Cnpj { get; set; } = string.Empty;
    public string RazaoSocial { get; set; } = string.Empty;
}

public record ClienteResponseDto(
    int Id,
    string Tipo,
    string Nome,
    string Email,
    string Telefone,
    int AgenciaId,
    string? Cpf,
    DateTime? DataNascimento,
    string? Cnpj,
    string? RazaoSocial);
