using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaySvc.Api.Data;

namespace PaySvc.Api.Controllers;

[ApiController]
[Route("services")]
[Authorize]
public class ServicesController : ControllerBase
{
    private readonly PayDbContext _db;
    public ServicesController(PayDbContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? query)
    {
        var q = _db.ServiceProviders.AsQueryable();
        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(term) || p.Code.ToLower().Contains(term) || p.Category.ToLower().Contains(term));
        }
        var items = await q.OrderBy(p => p.Name).ToListAsync();
        return Ok(items);
    }

    [HttpGet("{providerId:int}/debts")]
    public async Task<IActionResult> GetDebt([FromRoute] int providerId, [FromQuery] string reference)
    {
        var d = await _db.ServiceDebts.Include(x => x.Provider).FirstOrDefaultAsync(x => x.ProviderId == providerId && x.Reference == reference);
        if (d is null) return NotFound(new { message = "No debt found for this service/reference" });
        return Ok(new { totalAmount = d.TotalAmount, dueAt = d.DueAt, status = d.Status, reference = d.Reference });
    }
}
