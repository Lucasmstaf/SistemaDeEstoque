using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Shared;

namespace SistemaEstoque.Api.Data;

public class EstoqueDbContext : DbContext
{
    public EstoqueDbContext(DbContextOptions<EstoqueDbContext> options) : base(options) { }

    public DbSet<Produto> Produtos => Set<Produto>();
}
