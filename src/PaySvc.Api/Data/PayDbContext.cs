using Microsoft.EntityFrameworkCore;
using PaySvc.Api.Models;

// Alias para evitar conflicto con Microsoft.Extensions.DependencyInjection.ServiceProvider
using ServiceProviderModel = PaySvc.Api.Models.ServiceProvider;

namespace PaySvc.Api.Data;

public class PayDbContext : DbContext
{
    public PayDbContext(DbContextOptions<PayDbContext> opts) : base(opts) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<ServiceProviderModel> ServiceProviders => Set<ServiceProviderModel>();
    public DbSet<ServiceDebt> ServiceDebts => Set<ServiceDebt>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e => { e.HasIndex(x => x.Email).IsUnique(); });
        b.Entity<Account>(e => { e.Property(x => x.Balance).HasPrecision(18, 2); });

        b.Entity<ServiceProviderModel>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Code).IsUnique();
        });

        b.Entity<ServiceDebt>(e =>
        {
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.HasIndex(x => new { x.ProviderId, x.Reference }).IsUnique();
        });

        b.Entity<Payment>(e =>
        {
            e.Property(x => x.Amount).HasPrecision(18, 2);
            e.HasIndex(x => new { x.UserId, x.IdempotencyKey });
            e.HasIndex(x => new { x.UserId, x.PaidAt });
        });
    }
}

public static class SeedData
{
    public static async Task EnsureSeedAsync(PayDbContext db)
    {
        if (!await db.ServiceProviders.AnyAsync())
        {
            db.ServiceProviders.AddRange(
                new ServiceProviderModel { Id = 1, Code = "1", Name = "ANDE", Category = "public" },
                new ServiceProviderModel { Id = 2, Code = "2", Name = "TIGO", Category = "telecom" }
            );
        }

        if (!await db.Users.AnyAsync())
        {
            var user = new User
            {
                Email = "demo@demo.com",
                FullName = "Demo User",
                DocumentNumber = "1234567",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Passw0rd!")
            };
            db.Users.Add(user);
            db.Accounts.Add(new Account { User = user, Balance = 200000m });
        }

        if (!await db.ServiceDebts.AnyAsync())
        {
            db.ServiceDebts.Add(new ServiceDebt
            {
                ProviderId = 1,
                Reference = "1234567890",
                TotalAmount = 120000m,
                Status = "open"
            });
        }

        await db.SaveChangesAsync();
    }
}
