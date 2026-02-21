
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SaaS.Api.Data;

namespace SaaS.Api.Features;

public static class TenantEndpoints
{
    public static IEndpointRouteBuilder MapTenant(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tenant").RequireAuthorization();

        group.MapGet("/code", async (HttpContext ctx, AppDbContext db) =>
        {
            var uid = Guid.Parse(ctx.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var u = await db.Users.Include(x => x.Tenant).FirstAsync(x => x.Id == uid);
            return Results.Ok(new { u.Tenant!.Code });
        });
        return app;
    }
}
