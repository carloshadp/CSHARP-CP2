namespace ProjetoBanco.API.DTOs;

public class SolicitarContratacaoDto
{
    public int ClienteId { get; set; }
    public int ProdutoId { get; set; }
    // Emprestimo
    public int? ScoreCreditoInformado { get; set; }
    public decimal? ValorSolicitado { get; set; }
    public int? PrazoMeses { get; set; }
    // MaquinaDeCartao
    public decimal? VolumeMensalEstimado { get; set; }
}

public record ContratacaoResponseDto(
    int Id,
    int ClienteId,
    int ProdutoId,
    string Status,
    DateTime DataSolicitacao,
    DateTime? DataProcessamento,
    string? Observacao,
    decimal? TaxaJurosAplicada,
    decimal? TaxaMdrAplicada);
