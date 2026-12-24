using System.Security.Claims;
using OpenIddict.Validation.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Rise.Server.OAuth;

public static class MeEndpoint
{
    public static void MapMeEndpoint(this IEndpointRouteBuilder app)
    {
        // Tells you who the token belongs to.
        app.MapGet("/api/oauth/me", (ClaimsPrincipal user) => new
            {
                Name = user.Identity!.Name,
                StudentId = user.FindFirstValue("Id"),
                Roles = user.FindAll(Claims.Role).Select(c => c.Value)
            })
            // Token only: the login cookie doesn't count here.
            .RequireAuthorization(policy => policy
                .AddAuthenticationSchemes(OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme)
                .RequireAuthenticatedUser());
    }
}
