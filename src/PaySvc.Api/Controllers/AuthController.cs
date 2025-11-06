using Microsoft.AspNetCore.Mvc;
using PaySvc.Api.DTOs;
using PaySvc.Api.Services;

namespace PaySvc.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    private readonly JwtTokenService _jwt;
    public AuthController(AuthService auth, IConfiguration cfg)
    {
        _auth = auth;
        _jwt = new JwtTokenService(cfg);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var u = await _auth.RegisterAsync(req.Email, req.Password, req.FullName, req.DocumentNumber);
        return Created("", new { userId = u.Id });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var u = await _auth.ValidateAsync(req.Email, req.Password);
        var token = _jwt.CreateAccessToken(u.Id, u.Email);
        return Ok(new LoginResponse(token));
    }
}
