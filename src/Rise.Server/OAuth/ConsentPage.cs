using System.Net;
using Microsoft.AspNetCore.Antiforgery;
using static OpenIddict.Abstractions.OpenIddictConstants;
// Ardalis has an IResult too, we mean the ASP.NET one.
using IResult = Microsoft.AspNetCore.Http.IResult;

namespace Rise.Server.OAuth;

// The "Allow this app?" screen.
public static class ConsentPage
{
    public static IResult Show(string appName, IEnumerable<string> scopes,
        IEnumerable<KeyValuePair<string, string>> parameters, AntiforgeryTokenSet token)
    {
        var rights = "<li>Weten wie je bent</li>";
        if (scopes.Contains(OAuthSettings.LessonsRead))
            rights += "<li>Je lessen bekijken</li>";
        if (scopes.Contains(Scopes.OfflineAccess))
            rights += "<li>Ingelogd blijven, ook als je weg bent</li>";

        // Send the original request along, so we can finish it after your click.
        var hidden = string.Concat(parameters.Select(p => Hidden(p.Key, p.Value)));

        var html = $"""
            <!DOCTYPE html>
            <meta charset="utf-8">
            <title>Campus App</title>
            <body style="font-family:sans-serif;max-width:420px;margin:80px auto">
              <h2>{Encode(appName)} wil graag:</h2>
              <ul>{rights}</ul>
              <form method="post" action="/connect/authorize">
                {hidden}
                {Hidden(token.FormFieldName, token.RequestToken!)}
                <button name="consent" value="allow">Toestaan</button>
                <button name="consent" value="deny">Weigeren</button>
              </form>
            </body>
            """;

        return Results.Content(html, "text/html");
    }

    private static string Hidden(string name, string value) =>
        $"""<input type="hidden" name="{Encode(name)}" value="{Encode(value)}">""";

    // Stops someone from sneaking HTML into our page.
    private static string Encode(string text) => WebUtility.HtmlEncode(text);
}
