namespace FlashBank.AccountService.Models;

public class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Owner { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
