using Microsoft.EntityFrameworkCore;
using biblioteca.Model;
namespace biblioteca.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Libro> Libros => Set<Libro>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
}