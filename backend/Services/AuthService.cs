
using Microsoft.EntityFrameworkCore;
using SaaS.Api.Data;
using SaaS.Api.Domain;
using SaaS.Api.Utils;

namespace SaaS.Api.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    public AuthService(AppDbContext db) { _db = db; }

    public async Task<(AppUser user, Tenant tenant)> RegisterAsync(string email, string name, string password, string? tenantCode)
    {
        if (await _db.Users.AnyAsync(u => u.Email == email)) throw new InvalidOperationException("Email exists");
        Tenant tenant;
        if (!string.IsNullOrWhiteSpace(tenantCode))
        {
            tenant = await _db.Tenants.FirstOrDefaultAsync(t => t.Code == tenantCode) ?? throw new InvalidOperationException("Bad tenant code");
        }
        else
        {
            tenant = new Tenant { Name = $"{name}'s Team", Code = Guid.NewGuid().ToString("N")[..8] };
            _db.Tenants.Add(tenant);
            _db.Subscriptions.Add(new Subscription { TenantId = tenant.Id, Plan = "free", Active = true });
        }
        var user = new AppUser { Email = email, Name = name, TenantId = tenant.Id, Role = "Owner", PasswordHash = PasswordHasher.Hash(password) };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();
        return (user, tenant);
    }

    public async Task<AppUser?> ValidateAsync(string email, string password)
    {
        var u = await _db.Users.Include(x => x.Tenant).FirstOrDefaultAsync(x => x.Email == email);
        if (u == null) return null;
        return PasswordHasher.Verify(password, u.PasswordHash) ? u : null;
    }
}
