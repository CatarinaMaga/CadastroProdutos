using CadastroProdutos.Models;
using Microsoft.EntityFrameworkCore;

namespace CadastroProdutos.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Embalagem> Embalagens => Set<Embalagem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>().HasIndex(p => p.Codigo).IsUnique();
        modelBuilder.Entity<Produto>().Property(p => p.PrecoBase).HasPrecision(18, 2);
        modelBuilder.Entity<Embalagem>().Property(e => e.FatorConversao).HasPrecision(18, 4);
        modelBuilder.Entity<Embalagem>().Property(e => e.PrecoVenda).HasPrecision(18, 2);
        modelBuilder.Entity<Produto>().HasMany(p => p.Embalagens).WithOne(e => e.Produto)
            .HasForeignKey(e => e.ProdutoId).OnDelete(DeleteBehavior.Cascade);
    }
}
