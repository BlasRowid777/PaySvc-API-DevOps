using Microsoft.EntityFrameworkCore;
using PaySvc.Api.Data;
using PaySvc.Api.Models;

namespace PaySvc.Api.Services;

public class AuthService
{
    private readonly PayDbContext _db;
    public AuthService(PayDbContext db) { _db = db; }

    public async Task<User> RegisterAsync(string email, string pwd, string fullName, string doc)
    {
        if (await _db.Users.AnyAsync(u => u.Email == email.ToLower()))
            throw new InvalidOperationException("Email already used");

        var user = new User
        {
            Email = email.ToLower(),
            FullName = fullName,
            DocumentNumber = doc,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(pwd)
        };
        _db.Users.Add(user);
        _db.Accounts.Add(new Account { User = user, Balance = 0m });
        await _db.SaveChangesAsync();
        return user;
    }

    public async Task<User> ValidateAsync(string email, string pwd)
    {
        var user = await _db.Users.Include(x => x.Account).FirstOrDefaultAsync(u => u.Email == email.ToLower());
        if (user is null) throw new UnauthorizedAccessException("Invalid credentials");
        if (!BCrypt.Net.BCrypt.Verify(pwd, user.PasswordHash)) throw new UnauthorizedAccessException("Invalid credentials");
        return user;
    }
}
