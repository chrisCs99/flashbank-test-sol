using FlashBank.AccountService.Data;
using FlashBank.AccountService.Models;
using FlashBank.Shared.Contracts.Events;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace FlashBank.AccountService.Consumers;

public class TransactionCreatedConsumer : IConsumer<TransactionCreatedEvent>
{
    private readonly AppDbContext _db;
    private readonly ILogger<TransactionCreatedConsumer> _logger;

    public TransactionCreatedConsumer(AppDbContext db, ILogger<TransactionCreatedConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<TransactionCreatedEvent> context)
    {
        var evt = context.Message;

        var alreadyProcessed = await _db.ProcessedEvents
            .AnyAsync(pe => pe.TransactionId == evt.TransactionId);

        if (alreadyProcessed)
        {
            _logger.LogWarning("Duplicate event ignored: TransactionId={TransactionId}", evt.TransactionId);
            return;
        }

        var account = await _db.Accounts.FindAsync([evt.AccountId]);
        if (account is null)
        {
            _logger.LogError("Account {AccountId} not found for transaction {TransactionId}",
                evt.AccountId, evt.TransactionId);
            throw new InvalidOperationException($"Account {evt.AccountId} not found");
        }

        if (evt.Type == "CREDIT")
            account.Balance += evt.Amount;
        else if (evt.Type == "DEBIT")
            account.Balance -= evt.Amount;

        _db.ProcessedEvents.Add(new ProcessedEvent { TransactionId = evt.TransactionId });
        await _db.SaveChangesAsync();

        _logger.LogInformation("Account {AccountId} updated: {Type} {Amount} → new balance {Balance}",
            account.Id, evt.Type, evt.Amount, account.Balance);
    }
}
