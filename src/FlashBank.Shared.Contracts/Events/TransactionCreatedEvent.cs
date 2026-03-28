namespace FlashBank.Shared.Contracts.Events;

public record TransactionCreatedEvent
{
    public TransactionCreatedEvent() { }

    public TransactionCreatedEvent(
        Guid transactionId, Guid accountId, decimal amount, string type, DateTime occurredAt)
    {
        TransactionId = transactionId;
        AccountId     = accountId;
        Amount        = amount;
        Type          = type;
        OccurredAt    = occurredAt;
    }

    public Guid     TransactionId { get; init; }
    public Guid     AccountId     { get; init; }
    public decimal  Amount        { get; init; }
    public string   Type          { get; init; } = string.Empty;  // "DEBIT" | "CREDIT"
    public DateTime OccurredAt    { get; init; }
}
