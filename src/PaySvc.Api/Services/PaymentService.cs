using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PaySvc.Api.Data;
using PaySvc.Api.DTOs;
using PaySvc.Api.Models;

namespace PaySvc.Api.Services;

public class PaymentService
{
    private readonly PayDbContext _db;
    public PaymentService(PayDbContext db) { _db = db; }

    public async Task<Payment> CreateAsync(Guid userId, CreatePaymentRequest req, string idempotencyKey)
    {
        var existing = await _db.Payments.FirstOrDefaultAsync(p => p.UserId == userId && p.IdempotencyKey == idempotencyKey);
        if (existing is not null) return existing;

        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var account = await _db.Accounts.FirstOrDefaultAsync(a => a.UserId == userId);
            if (account is null) throw new InvalidOperationException("Account not found");

            var provider = await _db.ServiceProviders.FindAsync(req.ProviderId);
            if (provider is null) throw new InvalidOperationException("Provider not found");

            var debt = await _db.ServiceDebts.FirstOrDefaultAsync(d => d.ProviderId == req.ProviderId && d.Reference == req.Reference);
            if (debt is null) throw new InvalidOperationException("No debt found for this service/reference");

            if (req.AmountToPay <= 0m || req.AmountToPay > req.TotalDebtAmount)
                throw new InvalidOperationException("Invalid amount");

            if (account.Balance < req.AmountToPay)
                throw new InvalidOperationException("Insufficient balance");

            account.Balance -= req.AmountToPay;

            var remaining = debt.TotalAmount - req.AmountToPay;
            if (remaining <= 0m) { debt.TotalAmount = 0m; debt.Status = "closed"; }
            else { debt.TotalAmount = remaining; debt.Status = "partial"; }

            var payment = new Payment
            {
                UserId = userId,
                AccountId = account.Id,
                ProviderId = req.ProviderId,
                Reference = req.Reference,
                Amount = req.AmountToPay,
                Currency = "PYG",
                Status = "succeeded",
                IdempotencyKey = idempotencyKey,
                DetailsJson = JsonSerializer.Serialize(req.Metadata ?? new Dictionary<string, object>())
            };

            _db.Payments.Add(payment);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return payment;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<Payment>> ListByDateAsync(Guid userId, DateTimeOffset from, DateTimeOffset to)
    {
        return await _db.Payments
            .Where(p => p.UserId == userId && p.PaidAt >= from && p.PaidAt <= to)
            .OrderByDescending(p => p.PaidAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Payment>> ListByServiceAsync(Guid userId, int providerId)
    {
        return await _db.Payments
            .Where(p => p.UserId == userId && p.ProviderId == providerId)
            .OrderByDescending(p => p.PaidAt)
            .ToListAsync();
    }
}
