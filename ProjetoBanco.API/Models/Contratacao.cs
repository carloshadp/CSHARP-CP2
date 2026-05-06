namespace ProjetoBanco.API.Models;

public enum StatusContratacao
{
    Pendente,
    Aprovada,
    Reprovada
}

public class Contratacao
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int ProdutoId { get; set; }
    public StatusContratacao Status { get; set; } = StatusContratacao.Pendente;
    public DateTime DataSolicitacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataProcessamento { get; set; }
    public string? Observacao { get; set; }

    // Campos extras para regras de negócio
    public int? ScoreCreditoInformado { get; set; }       // usado pelo Emprestimo
    public decimal? ValorSolicitado { get; set; }          // usado pelo Emprestimo
    public int? PrazoMeses { get; set; }                   // usado pelo Emprestimo
    public decimal? TaxaJurosAplicada { get; set; }        // resultado do Emprestimo
    public decimal? VolumeMensalEstimado { get; set; }     // usado pela MaquinaDeCartao
    public decimal? TaxaMdrAplicada { get; set; }          // resultado da MaquinaDeCartao

    public Cliente Cliente { get; set; } = null!;
    public Produto Produto { get; set; } = null!;
}
