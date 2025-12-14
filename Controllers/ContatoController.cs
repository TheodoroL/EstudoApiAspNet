using EstudoApiAspNet.Context;
using EstudoApiAspNet.Models;
using Microsoft.AspNetCore.Mvc;

namespace EstudoApiAspNet.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContatoController : ControllerBase
{
    private readonly ContextDb _context;
    public ContatoController(ContextDb context)
    {
        _context = context;
    }
    [HttpPost]
    public IActionResult Criar(Contato contato)
    {
        _context.Add(contato);
        _context.SaveChanges();

        return CreatedAtAction(nameof(ObterPorId), new { id = contato.Id }, contato);
    }

    [HttpGet]
    public IActionResult ObterTodos()
    {
        var contatos = _context.Contatos.ToList();
        return Ok(contatos);
    }

    [HttpGet("{id}")]
    public IActionResult ObterPorId(int id)
    {
        var contato = _context.Contatos.Find(id);
        if (contato == null)
            return NotFound();

        return Ok(contato);
    }

    [HttpGet("por-nome")]
    public IActionResult ObterPorNome([FromQuery] string nome)
    {
        var contatos = _context.Contatos.Where(x => x.Nome.Contains(nome)).ToList();
        return Ok(contatos);
    }

    [HttpPut("{id}")]

    public IActionResult Atualizar(int id, Contato contato)
    {
        var contatoBanco = _context.Contatos.Find(id);
        if (contatoBanco == null)
            return NotFound();

        contatoBanco.Nome = contato.Nome;
        contatoBanco.Ativo = contato.Ativo;
        contatoBanco.Telefone = contato.Telefone;

        _context.Contatos.Update(contatoBanco);
        _context.SaveChanges();

        return Ok(contatoBanco);
    }


    [HttpDelete("{id}")]
    public IActionResult Deletar(int id)
    {
        var contatoBanco = _context.Contatos.Find(id);
        if (contatoBanco == null)
            return NotFound();

        _context.Contatos.Remove(contatoBanco);
        _context.SaveChanges();

        return NoContent();
    }
}