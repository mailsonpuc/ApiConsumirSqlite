
using ApiDbSqlite.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiDbSqlite.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<Pessoa> Pessoas { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pessoa>()
            .HasKey(p => p.Cpf);
    }

}