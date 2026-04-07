using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace FacturacionWeb.Models;

public partial class FacturacionProductoContext : DbContext
{
    public FacturacionProductoContext()
    {
    }

    public FacturacionProductoContext(DbContextOptions<FacturacionProductoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<DetalleFactura> DetalleFacturas { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }
        

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PK__t_client__D5946642FB8CA27E");

            entity.ToTable("t_clientes");

            entity.HasIndex(e => e.IdCliente, "U_Cliente").IsUnique();

            entity.Property(e => e.Domicilio)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<DetalleFactura>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__t_detall__E43646A54C42F7F7");

            entity.ToTable("t_detalleFactura");

            entity.HasIndex(e => e.IdDetalle, "U_Detalle").IsUnique();

            entity.HasOne(d => d.IdFacturaNavigation).WithMany(p => p.DetalleFacturas)
                .HasForeignKey(d => d.IdFactura)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__t_detalle__IdFac__2F10007B");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.DetalleFacturas)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__t_detalle__IdPro__300424B4");
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.HasKey(e => e.IdFactura).HasName("PK__t_factur__50E7BAF147FDBE4A");

            entity.ToTable("t_facturas");

            entity.HasIndex(e => e.IdFactura, "U_Factura").IsUnique();

            entity.Property(e => e.FechaHora).HasColumnType("datetime");
            entity.Property(e => e.NumeroFactura)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Facturas)
                .HasForeignKey(d => d.IdCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__t_factura__IdCli__2B3F6F97");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__t_produc__098892102B1D9EFC");

            entity.ToTable("t_productos");

            entity.HasIndex(e => e.IdProducto, "U_Producto").IsUnique();

            entity.Property(e => e.Costo).HasColumnType("numeric(5, 2)");
            entity.Property(e => e.Marca)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PrecioVenta).HasColumnType("numeric(5, 2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
