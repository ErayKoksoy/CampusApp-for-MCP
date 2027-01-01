using System.Security.Claims;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Rise.Server.OAuth;

public static class TokenEndpoint
{
    public static void MapTokenEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/connect/token", async (HttpContext http,
            UserManager<IdentityUser> users, SignInManager<IdentityUser> signIn) =>
        {
            const string scheme = OpenIddictServerAspNetCoreDefaults.AuthenticationScheme;
            var request = http.GetOpenIddictServerRequest()!;
            // OpenIddict already checked the client and the code or token.
            var user = (await http.AuthenticateAsync(scheme)).Principal!;

            // Refreshing? Make sure the account still exists and may sign in.
            if (request.IsRefreshTokenGrantType())
            {
                var account = await users.FindByIdAsync(user.GetClaim(Claims.Subject)!);
                if (account is null || !await signIn.CanSignInAsync(account))
                    return Results.Forbid(authenticationSchemes: [scheme]);
            }

            // Login or refresh: hand out what we stored.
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
            // No refresh token for this API token, only the user's app stays logged in.
            identity.SetScopes(user.GetScopes().Where(s => s != Scopes.OfflineAccess));
            identity.SetDestinations(_ => [Destinations.AccessToken]);

            return Results.SignIn(new ClaimsPrincipal(identity), authenticationScheme: scheme);
        });
    }
}
