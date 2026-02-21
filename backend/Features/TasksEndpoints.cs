
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaaS.Api.Data;
using SaaS.Api.Domain;

namespace SaaS.Api.Features;

public static class TasksEndpoints
{
    public static IEndpointRouteBuilder MapTasks(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/tasks").RequireAuthorization();

        group.MapGet("/", async ([FromQuery] Guid projectId, HttpContext ctx, AppDbContext db) =>
        {
            var tid = Guid.Parse(ctx.User.FindFirst("tenant")!.Value);
            var list = await db.Tasks.Where(t => t.TenantId == tid && t.ProjectId == projectId)
                                     .OrderByDescending(t => t.CreatedAt).ToListAsync();
            return Results.Ok(list);
        });

        group.MapPost("/", async ([FromBody] CreateTaskDto dto, HttpContext ctx, AppDbContext db) =>
        {
            var tid = Guid.Parse(ctx.User.FindFirst("tenant")!.Value);
            var t = new TaskItem { TenantId = tid, ProjectId = dto.ProjectId, Title = dto.Title };
            db.Tasks.Add(t); await db.SaveChangesAsync(); return Results.Created($"/tasks/{t.Id}", t);
        });

        group.MapPatch("/{id}", async (Guid id, [FromBody] UpdateTaskDto dto, HttpContext ctx, AppDbContext db) =>
        {
            var tid = Guid.Parse(ctx.User.FindFirst("tenant")!.Value);
            var t = await db.Tasks.FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tid);
            if (t == null) return Results.NotFound();
            if (dto.Title is not null) t.Title = dto.Title;
            if (dto.Done is not null) t.Done = dto.Done.Value;
            await db.SaveChangesAsync();
            return Results.Ok(t);
        });

        group.MapDelete("/{id}", async (Guid id, HttpContext ctx, AppDbContext db) =>
        {
            var tid = Guid.Parse(ctx.User.FindFirst("tenant")!.Value);
            var t = await db.Tasks.FirstOrDefaultAsync(x => x.Id == id && x.TenantId == tid);
            if (t == null) return Results.NotFound();
            db.Tasks.Remove(t); await db.SaveChangesAsync();
            return Results.NoContent();
        });

        return app;
    }

    public record CreateTaskDto(Guid ProjectId, string Title);
    public record UpdateTaskDto(string? Title, bool? Done);
}
