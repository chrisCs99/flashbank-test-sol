namespace FlashBank.AccountService.Models;

public class ProcessedEvent
{
    public Guid TransactionId { get; set; }
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}
