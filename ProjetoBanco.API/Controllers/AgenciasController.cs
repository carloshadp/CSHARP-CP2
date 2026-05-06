using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjetoBanco.API.Data;
using ProjetoBanco.API.DTOs;
using ProjetoBanco.API.Models;

namespace ProjetoBanco.API.Controllers;

[ApiController]
[Route("api/agencias")]
public class AgenciasController : ControllerBase
{
    private readonly BancoContext _context;

    public AgenciasController(BancoContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarAgenciaDto dto)
    {
        var existe = await _context.Agencias
            .Where(a => a.Numero == dto.Numero)
            .CountAsync() > 0;

        if (existe)
            return Conflict(new { mensagem = "Já existe uma agência com esse número." });

        var agencia = new Agencia
        {
            Nome = dto.Nome,
            Numero = dto.Numero,
            Cidade = dto.Cidade
        };

        _context.Agencias.Add(agencia);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(BuscarPorId), new { id = agencia.Id }, ToResponse(agencia));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> BuscarPorId(int id)
    {
        var agencia = await _context.Agencias.FindAsync(id);
        if (agencia is null) return NotFound();
        return Ok(ToResponse(agencia));
    }

    private static AgenciaResponseDto ToResponse(Agencia a) =>
        new(a.Id, a.Nome, a.Numero, a.Cidade);
}
