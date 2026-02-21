
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaaS.Api.Data;
using SaaS.Api.Domain;

namespace SaaS.Api.Features;

public static class ProjectsEndpoints
{
    public static IEndpointRouteBuilder MapProjects(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/projects").RequireAuthorization();

        group.MapGet("/", async (HttpContext ctx, AppDbContext db) =>
        {
            var tid = ctx.User.FindFirst("tenant")!.Value;
            var list = await db.Projects.Where(p => p.TenantId == Guid.Parse(tid)).OrderByDescending(p => p.CreatedAt).ToListAsync();
            return Results.Ok(list);
        });

        group.MapPost("/", async ([FromBody] CreateProjectDto dto, HttpContext ctx, AppDbContext db) =>
        {
            var tid = Guid.Parse(ctx.User.FindFirst("tenant")!.Value);
            var p = new Project { TenantId = tid, Name = dto.Name };
            db.Projects.Add(p); await db.SaveChangesAsync(); return Results.Created($"/projects/{p.Id}", p);
        });

        return app;
    }

    public record CreateProjectDto(string Name);
}
