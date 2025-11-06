namespace PaySvc.Api.Models;

public class ServiceDebt
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int ProviderId { get; set; }
    public ServiceProvider Provider { get; set; } = default!;
    public string Reference { get; set; } = default!;
    public decimal TotalAmount { get; set; }
    public DateOnly? DueAt { get; set; }
    public string Status { get; set; } = "open";
}
