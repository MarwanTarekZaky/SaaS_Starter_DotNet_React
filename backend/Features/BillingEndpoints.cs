
using Microsoft.AspNetCore.Mvc;

namespace SaaS.Api.Features;

public static class BillingEndpoints
{
    public static IEndpointRouteBuilder MapBilling(this IEndpointRouteBuilder app)
    {
        app.MapPost("/billing/webhook", ([FromHeader(Name="Stripe-Signature")] string? sig, HttpRequest req) =>
        {
            // TODO: verify signature; parse event; update Subscription
            return Results.Ok(new { received = true, signature = sig ?? string.Empty });
        });
        return app;
    }
}
