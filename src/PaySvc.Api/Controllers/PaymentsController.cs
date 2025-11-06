using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaySvc.Api.DTOs;
using PaySvc.Api.Services;
using System.Security.Claims;

namespace PaySvc.Api.Controllers;

[ApiController]
[Route("payments")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly PaymentService _svc;
    public PaymentsController(PaymentService svc) { _svc = svc; }

    private Guid GetUserId() => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub")!.Value);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePaymentRequest req, [FromHeader(Name="Idempotency-Key")] string idempKey)
    {
        if (string.IsNullOrWhiteSpace(idempKey)) return BadRequest(new { error = "Idempotency-Key header is required" });
        var userId = GetUserId();
        var pay = await _svc.CreateAsync(userId, req, idempKey);
        return Created("", new {
            paymentId = pay.Id,
            status = pay.Status,
            receipt = new { providerId = pay.ProviderId, reference = pay.Reference, amount = pay.Amount, currency = pay.Currency, paidAt = pay.PaidAt }
        });
    }

    [HttpGet]
    public async Task<IActionResult> ByDate([FromQuery] DateTimeOffset from, [FromQuery] DateTimeOffset to)
    {
        var userId = GetUserId();
        var items = await _svc.ListByDateAsync(userId, from, to);
        return Ok(items);
    }

    [HttpGet("by-service/{providerId:int}")]
    public async Task<IActionResult> ByService([FromRoute] int providerId)
    {
        var userId = GetUserId();
        var items = await _svc.ListByServiceAsync(userId, providerId);
        if (!items.Any()) return Ok(new { message = "Datos no encontrados" });
        return Ok(items);
    }
}
