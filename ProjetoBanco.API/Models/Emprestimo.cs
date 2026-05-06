namespace ProjetoBanco.API.Models;

public class Emprestimo : Produto
{
    public decimal ValorMinimo { get; set; }
    public decimal ValorMaximo { get; set; }
    public int PrazoMesesMaximo { get; set; }

    // Calcula taxa de juros mensal baseada no score de crédito (0-1000)
    // Score alto = taxa baixa; score baixo = taxa alta
    public static decimal CalcularTaxaJuros(int scoreCredito)
    {
        return scoreCredito switch
        {
            >= 800 => 0.89m,   // excelente: 0,89% a.m.
            >= 600 => 1.49m,   // bom: 1,49% a.m.
            >= 400 => 2.49m,   // regular: 2,49% a.m.
            >= 200 => 3.99m,   // baixo: 3,99% a.m.
            _ => 0m            // score insuficiente: não aprovado
        };
    }
}
