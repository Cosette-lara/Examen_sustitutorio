using ExamenProductosAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenProductosAPI.Data;

public class ProductosDbContext : DbContext
{
    public ProductosDbContext(
        DbContextOptions<ProductosDbContext> options
    ) : base(options)
    {
    }

    public DbSet<Producto> Productos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");

            entity.HasKey(p => p.IdProducto);

            entity.Property(p => p.IdProducto)
                .ValueGeneratedOnAdd();

            entity.Property(p => p.Nombre)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(p => p.Descripcion)
                .HasColumnType("varchar(250)")
                .HasMaxLength(250);

            entity.Property(p => p.Precio)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            entity.Property(p => p.Stock)
                .IsRequired();

            entity.Property(p => p.FechaRegistro)
                .HasColumnType("datetime")
                .IsRequired();

            entity.Property(p => p.Estado)
                .HasColumnType("bit")
                .IsRequired();
        });
    }
}