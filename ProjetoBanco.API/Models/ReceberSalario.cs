namespace ProjetoBanco.API.Models;

public class ReceberSalario : Produto
{
    public string EmpresaConveniada { get; set; } = string.Empty;
    public decimal SalarioMinimo { get; set; }
}
