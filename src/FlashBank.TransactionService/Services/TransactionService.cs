using FlashBank.Shared.Contracts.Events;
using FlashBank.TransactionService.Data;
using FlashBank.TransactionService.Infrastructure;
using FlashBank.TransactionService.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace FlashBank.TransactionService.Services;

public class TransactionService
{
    private readonly AppDbContext _db;
    private readonly CacheService _cache;

    public TransactionService(AppDbContext db, CacheService cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<Transaction> CreateAsync(
        Guid accountId, decimal amount, string type, CancellationToken ct)
    {
        var transaction = new Transaction
        {
            Id        = Guid.NewGuid(),
            AccountId = accountId,
            Amount    = amount,
            Type      = type.ToUpperInvariant(),
            CreatedAt = DateTime.UtcNow
        };

        var outboxMessage = new OutboxMessage
        {
            Id        = Guid.NewGuid(),
            EventType = nameof(TransactionCreatedEvent),
            Payload   = JsonSerializer.Serialize(new TransactionCreatedEvent(
                            transaction.Id,
                            transaction.AccountId,
                            transaction.Amount,
                            transaction.Type,
                            transaction.CreatedAt)),
            OccurredAt = DateTime.UtcNow
        };

        await using var dbTx = await _db.Database.BeginTransactionAsync(ct);
        _db.Transactions.Add(transaction);
        _db.OutboxMessages.Add(outboxMessage);
        await _db.SaveChangesAsync(ct);
        await dbTx.CommitAsync(ct);

        await _cache.InvalidateAccountHistoryAsync(accountId, ct);

        return transaction;
    }

    public async Task<HistoryResult> GetHistoryAsync(
        Guid accountId, DateTime? cursor, int size, CancellationToken ct)
    {
        size = Math.Clamp(size, 1, 100);

        var cacheKey = $"account:history:{accountId}:cursor:{cursor:O}:size:{size}";

        var cached = await _cache.GetAsync<HistoryResult>(cacheKey, ct);
        if (cached is not null)
            return cached;

        var query = _db.Transactions.Where(t => t.AccountId == accountId);

        if (cursor.HasValue)
            query = query.Where(t => t.CreatedAt < cursor.Value);

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Take(size)
            .ToListAsync(ct);

        var nextCursor = items.Count == size ? items[^1].CreatedAt : (DateTime?)null;
        var result = new HistoryResult(items, nextCursor);

        await _cache.SetAsync(cacheKey, result, TimeSpan.FromSeconds(300), ct);

        return result;
    }
}

public record HistoryResult(List<Transaction> Items, DateTime? NextCursor);
