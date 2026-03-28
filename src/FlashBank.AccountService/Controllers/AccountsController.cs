using FlashBank.AccountService.Data;
using FlashBank.AccountService.Models;

namespace FlashBank.AccountService.Controllers;

public static class AccountsController
{
    public static void MapAccountEndpoints(this WebApplication app)
    {
        app.MapPost("/accounts", async (
            CreateAccountRequest req,
            AppDbContext db,
            CancellationToken ct) =>
        {
            var account = new Account
            {
                Id        = Guid.NewGuid(),
                Owner     = req.Owner,
                Balance   = req.InitialBalance,
                CreatedAt = DateTime.UtcNow
            };

            db.Accounts.Add(account);
            await db.SaveChangesAsync(ct);

            return Results.Created($"/accounts/{account.Id}", account);
        })
        .WithName("CreateAccount");

        app.MapGet("/accounts/{id}", async (
            Guid id,
            AppDbContext db,
            CancellationToken ct) =>
        {
            var account = await db.Accounts.FindAsync([id], ct);
            return account is null ? Results.NotFound() : Results.Ok(account);
        })
        .WithName("GetAccount");
    }
}

public record CreateAccountRequest(string Owner, decimal InitialBalance = 0);
