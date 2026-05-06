using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoBanco.API.Data;
using ProjetoBanco.API.DTOs;
using ProjetoBanco.API.Models;

namespace ProjetoBanco.API.Controllers;

[ApiController]
[Route("api/contratacoes")]
public class ContratacoesController : ControllerBase
{
    private readonly BancoContext _context;

    public ContratacoesController(BancoContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> Solicitar([FromBody] SolicitarContratacaoDto dto)
    {
        var clienteExiste = await _context.Clientes
            .Where(c => c.Id == dto.ClienteId)
            .CountAsync() > 0;

        if (!clienteExiste)
            return NotFound(new { mensagem = "Cliente não encontrado." });

        var produto = await _context.Produtos.FindAsync(dto.ProdutoId);
        if (produto is null)
            return NotFound(new { mensagem = "Produto não encontrado." });

        var contratacao = new Contratacao
        {
            ClienteId = dto.ClienteId,
            ProdutoId = dto.ProdutoId,
            DataSolicitacao = DateTime.UtcNow,
            ScoreCreditoInformado = dto.ScoreCreditoInformado,
            ValorSolicitado = dto.ValorSolicitado,
            PrazoMeses = dto.PrazoMeses,
            VolumeMensalEstimado = dto.VolumeMensalEstimado
        };

        ProcessarContratacao(contratacao, produto);

        _context.Contratacoes.Add(contratacao);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ConsultarStatus), new { id = contratacao.Id }, ToResponse(contratacao));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ConsultarStatus(int id)
    {
        var contratacao = await _context.Contratacoes.FindAsync(id);
        if (contratacao is null) return NotFound();
        return Ok(ToResponse(contratacao));
    }

    private static void ProcessarContratacao(Contratacao contratacao, Produto produto)
    {
        contratacao.DataProcessamento = DateTime.UtcNow;

        if (produto is Emprestimo emprestimo)
        {
            var score = contratacao.ScoreCreditoInformado ?? 0;
            var taxa = Emprestimo.CalcularTaxaJuros(score);

            if (taxa == 0)
            {
                contratacao.Status = StatusContratacao.Reprovada;
                contratacao.Observacao = $"Score de crédito insuficiente ({score}). Mínimo necessário: 200.";
                return;
            }

            var valor = contratacao.ValorSolicitado ?? 0;
            if (valor < emprestimo.ValorMinimo || valor > emprestimo.ValorMaximo)
            {
                contratacao.Status = StatusContratacao.Reprovada;
                contratacao.Observacao = $"Valor fora do intervalo permitido ({emprestimo.ValorMinimo:C2} - {emprestimo.ValorMaximo:C2}).";
                return;
            }

            contratacao.TaxaJurosAplicada = taxa;
            contratacao.Status = StatusContratacao.Aprovada;
            contratacao.Observacao = $"Empréstimo aprovado. Taxa: {taxa}% a.m. Score: {score}.";
        }
        else if (produto is MaquinaDeCartao)
        {
            var volume = contratacao.VolumeMensalEstimado ?? 0;
            var taxa = MaquinaDeCartao.CalcularTaxaMdr(volume);

            contratacao.TaxaMdrAplicada = taxa;
            contratacao.Status = StatusContratacao.Aprovada;
            contratacao.Observacao = $"Máquina de cartão aprovada. Taxa MDR: {taxa}%. Volume estimado: {volume:C2}.";
        }
        else
        {
            contratacao.Status = StatusContratacao.Aprovada;
            contratacao.Observacao = "Contratação processada com sucesso.";
        }
    }

    private static ContratacaoResponseDto ToResponse(Contratacao c) =>
        new(c.Id, c.ClienteId, c.ProdutoId, c.Status.ToString(),
            c.DataSolicitacao, c.DataProcessamento, c.Observacao,
            c.TaxaJurosAplicada, c.TaxaMdrAplicada);
}
