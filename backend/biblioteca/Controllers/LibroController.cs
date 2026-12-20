using biblioteca.Data;
using biblioteca.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibroController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<LibroController> _logger;

    public LibroController(ILogger<LibroController> logger, AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    [HttpGet]
    public ActionResult<List<Libro>> VerLibros()
    {
        return Ok(_context.Libros.AsNoTracking().ToList());
    }

    [HttpGet("buscar")]
    public ActionResult<List<Libro>> BuscarPorTitulo(string titulo)
    {
        var resultados = _context.Libros
            .AsNoTracking()
            .Where(l => EF.Functions.ILike(l.Titulo, $"%{titulo}%"))
            .ToList();

        if (resultados.Count == 0)
        {
            return NotFound(new { mensaje = "No se encontraron libros." });
        }

        return Ok(resultados);
    }

    [HttpPost]
    public ActionResult AgregarLibro(Libro nuevoLibro)
    {
        _context.Libros.Add(nuevoLibro);
        _context.SaveChanges();

        return Ok(new { mensaje = "Libro agregado exitosamente.", libro = nuevoLibro });
    }
}