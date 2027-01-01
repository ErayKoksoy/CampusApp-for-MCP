using System.Security.Claims;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Rise.Server.OAuth;

public static class TokenEndpoint
{
    public static void MapTokenEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/connect/token", async (HttpContext http) =>
        {
            const string scheme = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme;
            var request = http.GetOpenIddictServerRequest()!;
            // OpenIddict already checked the client and the code or token.
            var user = (await http.AuthenticateAsync(scheme)).Principal!;

            // Normal login: hand out what we stored in the code.
            if (!request.IsTokenExchangeGrantType())
                return Results.SignIn(user, authenticationScheme: scheme);

            // Only tokens meant for the MCP server may be swapped.
            if (!user.HasAudience(OAuthSettings.McpServer))
                return Results.Forbid(authenticationSchemes: [scheme]);

            // New token for the API, with only what it needs.
            var identity = new ClaimsIdentity(
                TokenValidationParameters.DefaultAuthenticationType, Claims.Name, Claims.Role);
            identity.AddClaims(user.Claims.Where(c => c.Type is
                Claims.Subject or Claims.Name or Claims.Role or ClaimTypes.NameIdentifier or "Id"));
            // This new token is only meant for our API.
            identity.SetResources(OAuthSettings.Api);
            // Keep the rights the user's token already had.
            identity.SetScopes(user.GetScopes());
            identity.SetDestinations(_ => [Destinations.AccessToken]);

            return Results.SignIn(new ClaimsPrincipal(identity), authenticationScheme: scheme);
        });
    }
}
