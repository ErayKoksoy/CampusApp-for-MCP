using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Rise.Server.OAuth;

public static class TestClient
{
    public static async Task RegisterAsync(IServiceProvider services)
    {
        var manager = services.GetRequiredService<IOpenIddictApplicationManager>();

        // Already there? Then we're done.
        if (await manager.FindByClientIdAsync("campus-test") is not null) return;

        await manager.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = "campus-test",
            DisplayName = "Local test client",
            // Public client: no secret, so PKCE does the protecting.
            ClientType = ClientTypes.Public,
            // The only address we'll send the code back to.
            RedirectUris = { new Uri("https://localhost:5001/oauth-test") },
            // What this client is allowed to do.
            Permissions =
            {
                Permissions.Endpoints.Authorization,
                Permissions.Endpoints.Token,
                Permissions.GrantTypes.AuthorizationCode,
                Permissions.ResponseTypes.Code
            },
            Requirements = { Requirements.Features.ProofKeyForCodeExchange }
        });
    }
}
