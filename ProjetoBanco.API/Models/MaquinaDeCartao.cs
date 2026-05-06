namespace ProjetoBanco.API.Models;

public class MaquinaDeCartao : Produto
{
    public string Modelo { get; set; } = string.Empty;

    // Calcula taxa MDR com base no volume mensal estimado de vendas
    // Volume maior = taxa menor (negociação por volume)
    public static decimal CalcularTaxaMdr(decimal volumeMensalEstimado)
    {
        return volumeMensalEstimado switch
        {
            >= 100000 => 1.49m,  // grande volume: 1,49%
            >= 30000  => 1.99m,  // médio volume: 1,99%
            >= 10000  => 2.49m,  // pequeno volume: 2,49%
            _         => 2.99m   // micro: 2,99%
        };
    }
}
