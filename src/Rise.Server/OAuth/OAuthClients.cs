using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Rise.Server.OAuth;

// The apps that are allowed to sign in (local development).
public static class OAuthClients
{
    public static async Task RegisterAsync(IServiceProvider services)
    {
        await RegisterInspectorAsync(services);
        await RegisterClaudeAsync(services);
        await RegisterMcpServerAsync(services);
    }

    // Create the client, or update it when our settings changed.
    private static async Task SaveAsync(IOpenIddictApplicationManager manager,
        OpenIddictApplicationDescriptor client)
    {
        var existing = await manager.FindByClientIdAsync(client.ClientId!);
        if (existing is null) await manager.CreateAsync(client);
        else await manager.UpdateAsync(existing, client);
    }

    private static async Task RegisterInspectorAsync(IServiceProvider services)
    {
        var manager = services.GetRequiredService<IOpenIddictApplicationManager>();

        var inspector = new OpenIddictApplicationDescriptor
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
                Permissions.GrantTypes.RefreshToken,
                // May ask for tokens meant for our MCP server.
                Permissions.Prefixes.Resource + OAuthSettings.McpServer
            },
            Requirements = { Requirements.Features.ProofKeyForCodeExchange }
        };
        // May ask for every right we have.
        foreach (var scope in OAuthSettings.AllScopes)
            inspector.Permissions.Add(Permissions.Prefixes.Scope + scope);

        await SaveAsync(manager, inspector);
    }

    private static async Task RegisterClaudeAsync(IServiceProvider services)
    {
        var manager = services.GetRequiredService<IOpenIddictApplicationManager>();

        var claude = new OpenIddictApplicationDescriptor
        {
            ClientId = "claude",
            DisplayName = "Claude",
            ClientType = ClientTypes.Public,
            RedirectUris =
            {
                // Claude Code
                new Uri("http://localhost:6280/callback"),
                // Claude Desktop, through mcp-remote (uses 127.0.0.1 on Windows)
                new Uri("http://127.0.0.1:6281/oauth/callback")
            },
            Permissions =
            {
                Permissions.Endpoints.Authorization,
                Permissions.Endpoints.Token,
                Permissions.GrantTypes.AuthorizationCode,
                Permissions.ResponseTypes.Code,
                Permissions.GrantTypes.RefreshToken,
                // May ask for tokens meant for our MCP server.
                Permissions.Prefixes.Resource + OAuthSettings.McpServer
            },
            Requirements = { Requirements.Features.ProofKeyForCodeExchange }
        };
        // May ask for every right we have.
        foreach (var scope in OAuthSettings.AllScopes)
            claude.Permissions.Add(Permissions.Prefixes.Scope + scope);

        await SaveAsync(manager, claude);
    }

    private static async Task RegisterMcpServerAsync(IServiceProvider services)
    {
        var manager = services.GetRequiredService<IOpenIddictApplicationManager>();

        // Its id is its own address, so it matches the token's audience.
        const string clientId = OAuthSettings.McpServer;
        await SaveAsync(manager, new OpenIddictApplicationDescriptor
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
