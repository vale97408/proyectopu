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
    public DbSet<Tabla1> Tabla1s => Set<Tabla1>();
    public DbSet<Tabla2> Tabla2s => Set<Tabla2>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Tabla1>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Tabla1_pkey");

            entity.ToTable("Tabla1");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Columna2Fk).HasColumnName("Columna2FK");

            entity.HasOne(d => d.Columna2FkNavigation).WithMany(p => p.Tabla1s)
                .HasForeignKey(d => d.Columna2Fk)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("pk_tabla2");
        });

        modelBuilder.Entity<Tabla2>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("Tabla2_pkey");

            entity.ToTable("Tabla2");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Columna1).HasColumnName("columna1");
        });
    }
}