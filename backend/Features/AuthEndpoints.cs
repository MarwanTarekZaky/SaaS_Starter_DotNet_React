
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaaS.Api.Data;
using SaaS.Api.Services;

namespace SaaS.Api.Features;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuth(this IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/register", async ([FromBody] RegisterDto dto, AuthService auth, JwtService jwt) =>
        {
            var (user, tenant) = await auth.RegisterAsync(dto.Email, dto.Name, dto.Password, dto.TenantCode);
            var token = jwt.IssueToken(user.Id, tenant.Id, user.Role, user.Email);
            return Results.Extensions.TokenCookie(token, new { user = new { user.Id, user.Email, user.Name, tenant = new { tenant.Id, tenant.Name, tenant.Code } } });
        });

        app.MapPost("/auth/login", async ([FromBody] LoginDto dto, AuthService auth, JwtService jwt) =>
        {
            var user = await auth.ValidateAsync(dto.Email, dto.Password);
            if (user == null || user.TenantId == Guid.Empty) return Results.Unauthorized();
            var token = jwt.IssueToken(user.Id, user.TenantId, user.Role, user.Email);
            return Results.Extensions.TokenCookie(token, new { ok = true });
        });

        app.MapPost("/auth/logout", () => Results.Extensions.ClearToken());

        app.MapGet("/auth/me", [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)] (HttpContext ctx, AppDbContext db) =>
        {
            var uid = ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (uid is null) return Results.Unauthorized();
            var u = db.Users.Include(x => x.Tenant).FirstOrDefault(x => x.Id == Guid.Parse(uid));
            return u is null ? Results.Unauthorized() : Results.Ok(new { u.Id, u.Email, u.Name, u.Role, tenant = new { u.Tenant!.Id, u.Tenant.Name, u.Tenant.Code } });
        });
        return app;
    }

    public record RegisterDto(string Email, string Name, string Password, string? TenantCode);
    public record LoginDto(string Email, string Password);
}
