namespace PaySvc.Api.Models;

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public Guid AccountId { get; set; }
    public int ProviderId { get; set; }
    public string Reference { get; set; } = default!;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "PYG";
    public DateTimeOffset PaidAt { get; set; } = DateTimeOffset.UtcNow;
    public string Status { get; set; } = "succeeded";
    public string? IdempotencyKey { get; set; }
    public string DetailsJson { get; set; } = "{}";
}
