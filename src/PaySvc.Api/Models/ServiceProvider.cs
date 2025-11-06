namespace PaySvc.Api.Models;

public class ServiceProvider
{
    public int Id { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Category { get; set; } = default!;
}
