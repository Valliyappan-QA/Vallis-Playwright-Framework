using System.Threading.Tasks;
using Microsoft.Playwright;

public class LoginPage : BasePage
{
    // Selectors
    private const string UsernameSelector = "#user-name";
    private const string PasswordSelector = "#password";
    private const string LoginButtonSelector = "#login-button";
    private const string ErrorContainerSelector = ".error-message-container";
    private const string DataTestErrorSelector = "[data-test='error']";

    public LoginPage(IPage page) : base(page) { }

    public Task WaitForPageLoadedAsync() => WaitForSelectorAsync(LoginButtonSelector);

    public Task EnterUsernameAsync(string username) => FillAsync(UsernameSelector, username ?? string.Empty);

    public Task EnterPasswordAsync(string password) => FillAsync(PasswordSelector, password ?? string.Empty);

    public Task ClickLoginAsync() => ClickAsync(LoginButtonSelector);

    public Task WaitForInventoryPageAsync(int timeoutMs = 5000) => Page.WaitForURLAsync("**/inventory.html", new PageWaitForURLOptions { Timeout = timeoutMs });

    public bool IsOnInventoryPage() => GetCurrentUrl().Contains("inventory.html");

    public async Task<string> GetErrorMessageAsync()
    {
        if (await IsVisibleAsync(ErrorContainerSelector))
            return await GetTextAsync(ErrorContainerSelector);

        if (await IsVisibleAsync(DataTestErrorSelector))
            return await GetTextAsync(DataTestErrorSelector);

        return string.Empty;
    }
}

