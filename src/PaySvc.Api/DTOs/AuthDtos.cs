namespace PaySvc.Api.DTOs;

public record RegisterRequest(string Email, string Password, string FullName, string DocumentNumber);
public record LoginRequest(string Email, string Password);
public record LoginResponse(string AccessToken);
