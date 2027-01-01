using System.Net;
using Microsoft.AspNetCore.Antiforgery;
using static OpenIddict.Abstractions.OpenIddictConstants;
// Ardalis has an IResult too, we mean the ASP.NET one.
using IResult = Microsoft.AspNetCore.Http.IResult;

namespace Rise.Server.OAuth;

// The "Allow this app?" screen.
public static class ConsentPage
{
    // What the user reads for each right.
    private static readonly (string Scope, string Text)[] Rights =
    [
        (OAuthSettings.LessonsRead, "Je lessen bekijken"),
        (OAuthSettings.DeadlinesRead, "Je deadlines bekijken"),
        (OAuthSettings.NotificationsRead, "Je meldingen lezen"),
        (OAuthSettings.AbsencesRead, "Zien welke docenten afwezig zijn"),
        (Scopes.OfflineAccess, "Ingelogd blijven, ook als je weg bent")
    ];

    // How the page looks. The logo is white, so it sits on a black bar.
    private const string Style = """
        body { margin: 0; padding: 40px 16px; background: #f2f2f2; color: #111;
               font-family: sans-serif; font-size: 20px; line-height: 1.5; }
        main { max-width: 560px; margin: 0 auto; background: #fff; border-radius: 16px;
               overflow: hidden; box-shadow: 0 8px 30px rgba(0, 0, 0, .12); }
        header { background: #000; color: #fff; padding: 24px 32px; display: flex;
                 align-items: center; gap: 20px; font-size: 28px; font-weight: bold; }
        header img { width: 72px; height: 72px; }
        section { padding: 28px 32px 32px; }
        h1 { font-size: 26px; margin: 0 0 16px; }
        ul { list-style: none; margin: 0 0 28px; padding: 0; }
        li { display: flex; gap: 14px; padding: 12px 0; border-bottom: 1px solid #e5e5e5; }
        li::before { content: "\2713"; color: #1a7f37; font-weight: bold; }
        form { display: flex; gap: 12px; }
        button { flex: 1; padding: 16px; font: inherit; font-weight: bold; cursor: pointer;
                 border: 2px solid #000; border-radius: 10px; background: #fff; color: #000; }
        button[value="allow"] { background: #000; color: #fff; }
        """;

    public static IResult Show(string appName, IEnumerable<string> scopes,
        IEnumerable<KeyValuePair<string, string>> parameters, AntiforgeryTokenSet token)
    {
        var rights = "<li>Weten wie je bent</li>";
        // Only show the rights this app asks for.
        rights += string.Concat(Rights.Where(r => scopes.Contains(r.Scope))
            .Select(r => $"<li>{r.Text}</li>"));

        // Send the original request along, so we can finish it after your click.
        var hidden = string.Concat(parameters.Select(p => Hidden(p.Key, p.Value)));

        var html = $"""
            <!DOCTYPE html>
            <html lang="nl">
            <meta charset="utf-8">
            <meta name="viewport" content="width=device-width, initial-scale=1">
            <title>Campus App</title>
            <style>{Style}</style>
            <body>
              <main>
                <header>
                  <img src="/Images/logo-icon.png" alt="Logo">
                  Campus App
                </header>
                <section>
                  <h1>{Encode(appName)} wil graag:</h1>
                  <ul>{rights}</ul>
                  <form method="post" action="/connect/authorize">
                    {hidden}
                    {Hidden(token.FormFieldName, token.RequestToken!)}
                    <button name="consent" value="allow">Toestaan</button>
                    <button name="consent" value="deny">Weigeren</button>
                  </form>
                </section>
              </main>
            </body>
            </html>
            """;

        return Results.Content(html, "text/html");
    }

    private static string Hidden(string name, string value) =>
        $"""<input type="hidden" name="{Encode(name)}" value="{Encode(value)}">""";

    // Stops someone from sneaking HTML into our page.
    private static string Encode(string text) => WebUtility.HtmlEncode(text);
}
