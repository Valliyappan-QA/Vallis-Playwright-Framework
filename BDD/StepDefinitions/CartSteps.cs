using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;

[Binding]
public class CartSteps
{
    private readonly ScenarioContext _ctx;
    private IPage Page => (IPage)_ctx["PAGE"];
    private CartPage CartPage => new CartPage(Page);

    public CartSteps(ScenarioContext ctx) => _ctx = ctx;

    [When("User opens the cart")]
    public async Task WhenUserOpensTheCart()
    {
        await CartPage.OpenCartAsync();
    }

    [Then("The cart is empty")]
    public async Task ThenTheCartIsEmpty()
    {
        Assert.That(await CartPage.IsCartEmptyAsync(), Is.True, "Expected cart to be empty");
    }

    [Then(@"The cart contains ""(.*)""")]
    public async Task ThenTheCartContains(string name)
    {
        Assert.That(await CartPage.CartContainsAsync(name), Is.True, $"Expected cart to contain '{name}'");
    }

    [Then(@"The cart does not contain ""(.*)""")]
    public async Task ThenTheCartDoesNotContain(string name)
    {
        Assert.That(await CartPage.CartContainsAsync(name), Is.False, $"Expected cart to NOT contain '{name}'");
    }

    [When(@"User removes the product ""(.*)"" from the cart")]
    public async Task WhenUserRemovesProductFromCart(string name)
    {
        await CartPage.RemoveProductFromCartByNameAsync(name);
    }

    [When(@"User proceeds to checkout")]
    public async Task WhenUserProceedsToCheckout()
    {
        await CartPage.ProceedToCheckoutAsync();
    }

    [When(@"User provides checkout information ""(.*)"" ""(.*)"" ""(.*)""")]
    public async Task WhenUserProvidesCheckoutInfo(string first, string last, string postal)
    {
        await CartPage.ProvideCheckoutInformationAsync(first, last, postal);
        await CartPage.FinishCheckoutAsync();
    }

    [Then("Order confirmation page is displayed")]
    public async Task ThenOrderConfirmationDisplayed()
    {
        Assert.That(await CartPage.IsOrderConfirmationDisplayedAsync(), Is.True, "Order confirmation not displayed");
    }
}