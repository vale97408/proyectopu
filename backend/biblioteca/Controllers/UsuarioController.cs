using biblioteca.Data;
using biblioteca.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace biblioteca.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<UsuarioController> _logger;

    public UsuarioController(ILogger<UsuarioController> logger, AppDbContext context) // inyectamos AppDbcontext
    {
        _logger = logger;
        _context = context;
    }

    [HttpGet]
    public ActionResult<List<Usuario>> VerUsuario()
    {
        return Ok(_context.Usuarios.AsNoTracking().ToList());
    
    }

    [HttpGet("buscar")]
    public ActionResult<List<Usuario>> BuscarPorNombre(string nombre)
    {
        var resultados = _context.Usuarios.AsNoTracking().Where(l => EF.Functions.ILike(l.Nombre, $"%{nombre}%")).ToList();

        if (resultados.Count == 0)
        {
            return NotFound(new { mensaje = "No se encontraron usuarios." });
        }

        return Ok(resultados);
    }

    [HttpPost]
    public ActionResult AgregarUsuario(Usuario nuevoUsuario)
    {
        _context.Usuarios.Add(nuevoUsuario);
        _context.SaveChanges();

        return Ok(new { mensaje = "Usuario agregado exitosamente.", usuario = nuevoUsuario});
    }
}