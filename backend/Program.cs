
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using SaaS.Api.Data;
using SaaS.Api.Features;
using SaaS.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Db
var conn = builder.Configuration.GetConnectionString("Postgres")!;
builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(conn));

// Redis (not heavily used yet; ready for caching)
var redisHost = builder.Configuration["Redis:Host"] ?? "localhost:6379";
builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisHost));

// Auth
var key = Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!);
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JWT:Issuer"],
            ValidAudience = builder.Configuration["JWT:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(key)
        };
    });

builder.Services.AddAuthorization();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DI
builder.Services.AddScoped<AuthService>();
builder.Services.AddSingleton<JwtService>();

var app = builder.Build();

// CORS
var origins = app.Configuration["CORS:Origins"]?.Split(',') ?? new[] { "http://localhost:3000" };
app.UseCors(p => p.WithOrigins(origins).AllowCredentials().AllowAnyHeader().AllowAnyMethod());

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();

app.MapAuth();
app.MapProjects();
app.MapTasks();
app.MapTenant();
app.MapBilling();

// Cookie helpers for token
public static class ResultsExtensions
{
    public static IResult TokenCookie(this IResultExtensions _, string token, object body)
    {
        var r = Results.Ok(body);
        r.Headers.Append("Set-Cookie", $"access_token={token}; Path=/; HttpOnly; Secure; SameSite=None; Max-Age=43200");
        return r;
    }
    public static IResult ClearToken(this IResultExtensions _)
    {
        var r = Results.Ok(new { ok = true });
        r.Headers.Append("Set-Cookie", "access_token=; Path=/; HttpOnly; Secure; SameSite=None; Max-Age=0");
        return r;
    }
}

// Auto-migrate
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();
