using FlashBank.TransactionService.Models;
using Microsoft.EntityFrameworkCore;

namespace FlashBank.TransactionService.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Amount).HasColumnType("numeric(18,2)");
            e.HasIndex(t => new { t.AccountId, t.CreatedAt })
             .HasDatabaseName("idx_transactions_account_date");
        });

        modelBuilder.Entity<OutboxMessage>(e =>
        {
            e.HasKey(o => o.Id);
            e.Property(o => o.Payload).HasColumnType("jsonb");
            e.HasIndex(o => o.ProcessedAt)
             .HasDatabaseName("idx_outbox_unprocessed");
        });
    }
}
