using Microsoft.EntityFrameworkCore;
using Oficina.Core;

namespace Oficina.Api.Data;

public class OficinaContext(DbContextOptions<OficinaContext> opt) : DbContext(opt)
{
	public DbSet<Cliente> Clientes => Set<Cliente>();
	public DbSet<Produto> Produtos => Set<Produto>();
	public DbSet<OrdemDeServico> Ordens => Set<OrdemDeServico>();
	public DbSet<Usuario> Usuarios => Set<Usuario>();

	protected override void OnModelCreating(ModelBuilder b)
	{
		b.Entity<Cliente>().HasIndex(x => x.CpfCnpj).IsUnique();
		b.Entity<Produto>().HasIndex(x => x.Sku).IsUnique();
	}
}
