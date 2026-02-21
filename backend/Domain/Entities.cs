
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaaS.Api.Domain;

public class Tenant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(128)] public string Name { get; set; } = string.Empty;
    [MaxLength(12)] public string Code { get; set; } = string.Empty; // invite code
    public List<AppUser> Users { get; set; } = new();
}

public class AppUser
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [MaxLength(256)] public string Email { get; set; } = string.Empty;
    [MaxLength(128)] public string Name { get; set; } = string.Empty;
    [MaxLength(512)] public string PasswordHash { get; set; } = string.Empty;
    [MaxLength(32)] public string Role { get; set; } = "Owner"; // Owner/Admin/Member
    public Guid TenantId { get; set; }
    public Tenant? Tenant { get; set; }
}

public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    [MaxLength(128)] public string Name { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid ProjectId { get; set; }
    [MaxLength(256)] public string Title { get; set; } = string.Empty;
    public bool Done { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public class Subscription
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    [MaxLength(64)] public string Plan { get; set; } = "free";
    public bool Active { get; set; } = true;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
