using biblioteca.Data;
using biblioteca.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Controllers;

[ApiController]
[Route("api/[controller]")]
public class Tabla1Controller : ControllerBase
{
    private readonly AppDbContext _context;

    public Tabla1Controller(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var lista = _context.Tabla1s.Include(t => t.Columna2FkNavigation).ToList();
        return Ok(lista);
    }

    [HttpGet("{id}")]
    public IActionResult GetPorId(int id)
    {
        var item = _context.Tabla1s.Include(t => t.Columna2FkNavigation).FirstOrDefault(t => t.Id == id);

        if (item == null) return NotFound();
        return Ok(item);
    }

    [HttpPost]
    public IActionResult AltaRegistro(Tabla1 tabla1)
    {
        _context.Tabla1s.Add(tabla1);
        _context.SaveChanges();
        return CreatedAtAction(nameof(Get), new { id = tabla1.Id }, tabla1);
    }

    [HttpPut("{id}")]
    public IActionResult ModificarRegistro(int id, Tabla1 tabla1)
    {
        if (id != tabla1.Id) return BadRequest();

        _context.Entry(tabla1).State = EntityState.Modified;
        _context.SaveChanges();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult BorrarRegistro(int id)
    {
        var item = _context.Tabla1s.Find(id);
        if (item == null) return NotFound();

        _context.Tabla1s.Remove(item);
        _context.SaveChanges();
        return NoContent();
    }
}