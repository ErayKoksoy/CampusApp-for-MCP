using Microsoft.AspNetCore.Components;
using Rise.Shared.Identity.Accounts;

namespace Rise.Client.Identity;

public partial class Login
{
    [SupplyParameterFromQuery] private string? ReturnUrl { get; set; }

    private AccountRequest.Login _model = new();
    private Result _result = new();
    [Inject] public required IAccountManager AccountManager { get; set; }
    [Inject] public required NavigationManager Navigation { get; set; }

    public async Task LoginUser()
    {
        _result = await AccountManager.LoginAsync(_model.Email!, _model.Password!);

        if (_result.IsSuccess)
        {
            // Only go to pages inside Campus App.
            var target = IsLocalUrl(ReturnUrl) ? ReturnUrl! : "/";

            // /connect/... lives on the server, so the browser really has to load it.
            Navigation.NavigateTo(target, forceLoad: target.StartsWith("/connect/"));
        }
    }

    // Must start with one slash: "//site.com" would leave Campus App.
    private static bool IsLocalUrl(string? url) =>
        url is ['/', ..] && !url.StartsWith("//")
        && !url.Contains('\\') && !url.Any(char.IsControl);

    private async Task DevLogin()
    {
        _model.Email = "jane.doe@student.hogent.be";
        _model.Password = "A1b2C3!";
        await LoginUser();
    }
}