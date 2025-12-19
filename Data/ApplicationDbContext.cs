using CredBr.Desafio.Models;
using Microsoft.EntityFrameworkCore;

namespace CredBr.Desafio.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<NotaFiscal> NotasFiscais { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<NotaFiscal>(entity =>
        {
            entity.ToTable("NotasFiscais");
            
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Numero)
                .IsRequired()
                .HasMaxLength(50);
            
            entity.Property(e => e.CnpjPrestador)
                .IsRequired()
                .HasMaxLength(14);
            
            entity.Property(e => e.CnpjTomador)
                .IsRequired()
                .HasMaxLength(14);
            
            entity.Property(e => e.DescricaoServico)
                .IsRequired()
                .HasMaxLength(500);
            
            entity.Property(e => e.ValorTotal)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            
            entity.Property(e => e.DataEmissao)
                .IsRequired();
            
            entity.Property(e => e.DataCadastro)
                .IsRequired();
            
            // Índice para melhor performance em consultas
            entity.HasIndex(e => e.Numero);
            entity.HasIndex(e => e.CnpjPrestador);
            entity.HasIndex(e => e.CnpjTomador);
        });
    }
}

