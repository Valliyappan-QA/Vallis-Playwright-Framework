using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;

[Binding]
public class LoginSteps
{
    private readonly ScenarioContext _ctx;
    private IPage Page => (IPage)_ctx["PAGE"];
    private LoginPage LoginPage => new LoginPage(Page);

    public LoginSteps(ScenarioContext ctx) => _ctx = ctx;

    [Given(@"User is on the SauceDemo login page")]
    public async Task GivenUserIsOnTheSauceDemoLoginPage()
    {
        await LoginPage.WaitForPageLoadedAsync();
        var title = await Page.TitleAsync();
        Assert.That(title.Contains("Swag Labs") || Page.Url.Contains("saucedemo"), "Login page not loaded as expected");
    }

    [When(@"User enters username ""(.*)""")]
    public async Task WhenUserEntersUsername(string username)
    {
        await LoginPage.EnterUsernameAsync(username);
    }

    [When(@"User enters password ""(.*)""")]
    public async Task WhenUserEntersPassword(string password)
    {
        await LoginPage.EnterPasswordAsync(password);
    }

    [When(@"User clicks on login button")]
    public async Task WhenUserClicksOnLoginButton()
    {
        await LoginPage.ClickLoginAsync();
    }

    [Then(@"User should see ""(.*)""")]
    public async Task ThenUserShouldSee(string expectedResult)
    {
        if (!string.IsNullOrEmpty(expectedResult) && expectedResult.Contains("Inventory page"))
        {
            await LoginPage.WaitForInventoryPageAsync();
            Assert.That(LoginPage.IsOnInventoryPage(), "Inventory page not displayed");
            return;
        }

        var message = await LoginPage.GetErrorMessageAsync();
        Assert.That(!string.IsNullOrEmpty(message) && message.Contains(expectedResult), $"Expected to see '{expectedResult}' but actual message was '{message}'");
    }
}
