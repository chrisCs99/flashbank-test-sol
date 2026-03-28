using AppSvc = FlashBank.TransactionService.Services.TransactionService;

namespace FlashBank.TransactionService.Controllers;

public static class TransactionsController
{
    public static void MapTransactionEndpoints(this WebApplication app)
    {
        app.MapPost("/transactions", async (
            CreateTransactionRequest req,
            AppSvc svc,
            CancellationToken ct) =>
        {
            if (req.Amount <= 0)
                return Results.BadRequest("Amount must be greater than zero");

            if (req.Type is not ("DEBIT" or "CREDIT"))
                return Results.BadRequest("Type must be DEBIT or CREDIT");

            var tx = await svc.CreateAsync(req.AccountId, req.Amount, req.Type, ct);
            return Results.Created($"/transactions/{tx.Id}", tx);
        })
        .WithName("CreateTransaction");

        app.MapGet("/accounts/{id}/history", async (
            Guid id,
            AppSvc svc,
            CancellationToken ct,
            DateTime? cursor = null,
            int size = 20) =>
        {
            var result = await svc.GetHistoryAsync(id, cursor, size, ct);
            return Results.Ok(result);
        })
        .WithName("GetAccountHistory");
    }
}

public record CreateTransactionRequest(Guid AccountId, decimal Amount, string Type);
