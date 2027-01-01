using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Rise.Server.OAuth;

public static class TestClient
{
    public static async Task RegisterInspectorAsync(IServiceProvider services)
    {
        var manager = services.GetRequiredService<IOpenIddictApplicationManager>();

        if (await manager.FindByClientIdAsync("mcp-inspector") is not null) return;

        await manager.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = "mcp-inspector",
            DisplayName = "MCP Inspector",
            ClientType = ClientTypes.Public,
            // Inspector can be opened on either address.
            RedirectUris =
            {
                new Uri("http://localhost:6274/oauth/callback"),
                new Uri("http://127.0.0.1:6274/oauth/callback")
            },
            Permissions =
            {
                Permissions.Endpoints.Authorization,
                Permissions.Endpoints.Token,
                Permissions.GrantTypes.AuthorizationCode,
                Permissions.ResponseTypes.Code,
                // May ask for tokens meant for our MCP server.
                Permissions.Prefixes.Resource + "http://localhost:5100/mcp"
            },
            Requirements = { Requirements.Features.ProofKeyForCodeExchange }
        });
    }

    public static async Task RegisterMcpServerAsync(IServiceProvider services)
    {
        var manager = services.GetRequiredService<IOpenIddictApplicationManager>();

        // Its id is its own address, so it matches the token's audience.
        const string clientId = "http://localhost:5100/mcp";
        if (await manager.FindByClientIdAsync(clientId) is not null) return;

        await manager.CreateAsync(new OpenIddictApplicationDescriptor
        {
            ClientId = clientId,
            ClientSecret = Environment.GetEnvironmentVariable("MCP_CLIENT_SECRET")
                ?? throw new InvalidOperationException("MCP_CLIENT_SECRET is not set."),
            ClientType = ClientTypes.Confidential,
            // Only allowed to swap tokens.
            Permissions = { Permissions.Endpoints.Token, Permissions.GrantTypes.TokenExchange }
        });
    }
}
