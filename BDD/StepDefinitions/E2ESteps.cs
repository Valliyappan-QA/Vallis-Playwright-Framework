using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;

[Binding]
public class E2ESteps
{
    private readonly ScenarioContext _ctx;
    private IPage Page => (IPage)_ctx["PAGE"];
    private LoginPage LoginPage => new LoginPage(Page);
    private ProductPage ProductPage => new ProductPage(Page);
    private CartPage CartPage => new CartPage(Page);

    public E2ESteps(ScenarioContext ctx) => _ctx = ctx;

    [When(@"User logs in as ""(.*)"" with password ""(.*)""")]
    public async Task WhenUserLogsIn(string username, string password)
    {
        await LoginPage.WaitForPageLoadedAsync();
        await LoginPage.EnterUsernameAsync(username);
        await LoginPage.EnterPasswordAsync(password);
        await LoginPage.ClickLoginAsync();
        await LoginPage.WaitForInventoryPageAsync();
        Assert.That(LoginPage.IsOnInventoryPage(), "Login failed or inventory page not displayed");
    }

    [When(@"User adds the product ""(.*)"" to the cart")]
    public async Task WhenUserAddsProduct(string name)
    {
        await ProductPage.AddProductToCartByNameAsync(name);
        // quick assertion that cart badge increased
        var count = await ProductPage.GetCartBadgeCountAsync();
        Assert.That(count, Is.GreaterThanOrEqualTo(1), "Product was not added to cart");
    }

    [When(@"User proceeds to checkout with first name ""(.*)"" last name ""(.*)"" postal code ""(.*)""")]
    public async Task WhenUserProceedsToCheckout(string first, string last, string postal)
    {
        await CartPage.OpenCartAsync();
        await CartPage.ProceedToCheckoutAsync();
        await CartPage.ProvideCheckoutInformationAsync(first, last, postal);
        await CartPage.FinishCheckoutAsync();
    }

    [Then(@"Order confirmation page is displayed")]
    public async Task ThenOrderConfirmationDisplayed()
    {
        Assert.That(await CartPage.IsOrderConfirmationDisplayedAsync(), Is.True, "Order confirmation not displayed");
    }
}
