using FlashBank.AccountService.Models;
using Microsoft.EntityFrameworkCore;

namespace FlashBank.AccountService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<ProcessedEvent> ProcessedEvents => Set<ProcessedEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.Balance).HasColumnType("numeric(18,2)");
        });

        modelBuilder.Entity<ProcessedEvent>(e =>
        {
            e.HasKey(pe => pe.TransactionId);
        });
    }
}
