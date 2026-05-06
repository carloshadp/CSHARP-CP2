using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoBanco.API.Data;
using ProjetoBanco.API.Models;

namespace ProjetoBanco.API.Controllers;

[ApiController]
[Route("api/produtos")]
public class ProdutosController : ControllerBase
{
    private readonly BancoContext _context;

    public ProdutosController(BancoContext context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var produtos = await _context.Produtos.ToListAsync();
        return Ok(produtos.Select(p => new
        {
            p.Id,
            p.Nome,
            p.Descricao,
            Tipo = p.GetType().Name
        }));
    }

    [HttpPost("seed")]
    public async Task<IActionResult> Seed()
    {
        var jaExiste = await _context.Produtos.CountAsync() > 0;
        if (jaExiste)
            return Conflict(new { mensagem = "Produtos já cadastrados." });

        _context.Emprestimos.Add(new Emprestimo
        {
            Nome = "Emprestimo Pessoal",
            Descricao = "Credito pessoal com taxa baseada no score de credito",
            ValorMinimo = 500,
            ValorMaximo = 50000,
            PrazoMesesMaximo = 60
        });

        _context.MaquinasDeCartao.Add(new MaquinaDeCartao
        {
            Nome = "Maquininha Pro",
            Descricao = "Maquina de cartao com taxa MDR variavel por volume de vendas",
            Modelo = "POS-2024"
        });

        _context.ReceberSalarios.Add(new ReceberSalario
        {
            Nome = "Portabilidade Salarial",
            Descricao = "Receba seu salario direto na conta digital",
            EmpresaConveniada = "Qualquer empresa conveniada",
            SalarioMinimo = 1412
        });

        await _context.SaveChangesAsync();
        return Ok(new { mensagem = "Produtos cadastrados com sucesso." });
    }
}
