using Microsoft.EntityFrameworkCore;
using CatalogoProdutos.Api.Models;

namespace CatalogoProdutos.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) {}

    public DbSet<Produto> Produtos { get; set; }
}
