using System.Collections.Immutable;
using System.Security.Claims;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Rise.Server.OAuth;

public static class AuthorizationEndpoint
{
    public static void MapAuthorizationEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/connect/authorize", async (HttpContext http) =>
        {
            // Are you already logged in with the normal cookie?
            var cookie = await http.AuthenticateAsync(IdentityConstants.ApplicationScheme);
            if (!cookie.Succeeded)
            {
                // Nope: log in first, then come back here.
                var returnUrl = http.Request.Path + http.Request.QueryString;
                return Results.Redirect($"/login?returnUrl={Uri.EscapeDataString(returnUrl)}");
            }

            var user = cookie.Principal;
            var identity = new ClaimsIdentity(
                TokenValidationParameters.DefaultAuthenticationType, Claims.Name, Claims.Role);

            // Only put in the token what the API really needs.
            identity.SetClaim(Claims.Subject, user.FindFirstValue(ClaimTypes.NameIdentifier))
                .SetClaim(Claims.Name, user.Identity!.Name)
                // The services look up the student with this claim.
                .SetClaim(ClaimTypes.NameIdentifier, user.FindFirstValue(ClaimTypes.NameIdentifier))
                .SetClaim("Id", user.FindFirstValue("Id")) // the student's ID in the database
                .SetClaims(Claims.Role, user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToImmutableArray());

            var request = http.GetOpenIddictServerRequest()!;
            identity.SetScopes(request.GetScopes());
            // Stamp the token with who it's meant for.
            identity.SetResources(request.GetResources());
            identity.SetDestinations(_ => [Destinations.AccessToken]);

            // OpenIddict turns this into a code and sends you back to the client.
            return Results.SignIn(new ClaimsPrincipal(identity),
                authenticationScheme: OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
        });
    }
}
