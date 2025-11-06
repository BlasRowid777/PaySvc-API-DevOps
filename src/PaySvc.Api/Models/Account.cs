namespace PaySvc.Api.Models;

public class Account
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = default!;
    public string Currency { get; set; } = "PYG";
    public decimal Balance { get; set; } = 0m;
}
