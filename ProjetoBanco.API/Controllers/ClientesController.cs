using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoBanco.API.Data;
using ProjetoBanco.API.DTOs;
using ProjetoBanco.API.Models;

namespace ProjetoBanco.API.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly BancoContext _context;

    public ClientesController(BancoContext context) => _context = context;

    [HttpPost("pf")]
    public async Task<IActionResult> CriarPF([FromBody] CriarPessoaFisicaDto dto)
    {
        var agenciaExiste = await _context.Agencias
            .Where(a => a.Id == dto.AgenciaId)
            .CountAsync() > 0;

        if (!agenciaExiste)
            return NotFound(new { mensagem = "Agência não encontrada." });

        var cpfDuplicado = await _context.PessoasFisicas
            .Where(p => p.Cpf == dto.Cpf)
            .CountAsync() > 0;

        if (cpfDuplicado)
            return Conflict(new { mensagem = "CPF já cadastrado." });

        var pf = new PessoaFisica
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Telefone = dto.Telefone,
            AgenciaId = dto.AgenciaId,
            Cpf = dto.Cpf,
            DataNascimento = dto.DataNascimento
        };

        _context.PessoasFisicas.Add(pf);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(BuscarPorId), new { id = pf.Id }, ToResponse(pf));
    }

    [HttpPost("pj")]
    public async Task<IActionResult> CriarPJ([FromBody] CriarPessoaJuridicaDto dto)
    {
        var agenciaExiste = await _context.Agencias
            .Where(a => a.Id == dto.AgenciaId)
            .CountAsync() > 0;

        if (!agenciaExiste)
            return NotFound(new { mensagem = "Agência não encontrada." });

        var cnpjDuplicado = await _context.PessoasJuridicas
            .Where(p => p.Cnpj == dto.Cnpj)
            .CountAsync() > 0;

        if (cnpjDuplicado)
            return Conflict(new { mensagem = "CNPJ já cadastrado." });

        var pj = new PessoaJuridica
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Telefone = dto.Telefone,
            AgenciaId = dto.AgenciaId,
            Cnpj = dto.Cnpj,
            RazaoSocial = dto.RazaoSocial
        };

        _context.PessoasJuridicas.Add(pj);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(BuscarPorId), new { id = pj.Id }, ToResponse(pj));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente is null) return NotFound();
        return Ok(ToResponse(cliente));
    }

    private static ClienteResponseDto ToResponse(Cliente c) => c switch
    {
        PessoaFisica pf => new ClienteResponseDto(
            pf.Id, "PF", pf.Nome, pf.Email, pf.Telefone, pf.AgenciaId,
            pf.Cpf, pf.DataNascimento, null, null),
        PessoaJuridica pj => new ClienteResponseDto(
            pj.Id, "PJ", pj.Nome, pj.Email, pj.Telefone, pj.AgenciaId,
            null, null, pj.Cnpj, pj.RazaoSocial),
        _ => new ClienteResponseDto(c.Id, "?", c.Nome, c.Email, c.Telefone, c.AgenciaId,
            null, null, null, null)
    };
}
