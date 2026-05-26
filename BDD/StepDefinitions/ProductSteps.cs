using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;

[Binding]
public class ProductSteps
{
    private readonly ScenarioContext _ctx;
    private IPage Page => (IPage)_ctx["PAGE"];
    private ProductPage ProductPage => new ProductPage(Page);

    public ProductSteps(ScenarioContext ctx) => _ctx = ctx;

    [When("User views the products list")]
    public async Task WhenUserViewsProductsList()
    {
        await ProductPage.WaitForProductsAsync();
    }

    [Then("The products grid is displayed")]
    public async Task ThenProductsGridDisplayed()
    {
        Assert.That(await ProductPage.IsProductsGridDisplayedAsync(), "Products grid not displayed");
    }

    [When(@"User adds the product ""(.*)"" to the cart")]
    public async Task WhenUserAddsProductToCart(string name)
    {
        await ProductPage.AddProductToCartByNameAsync(name);
    }

    [Then(@"The cart badge shows ""(.*)""")]
    public async Task ThenCartBadgeShows(string expected)
    {
        var count = await ProductPage.GetCartBadgeCountAsync();
        Assert.That(count, Is.EqualTo(int.Parse(expected)));
    }

    [Given(@"The product ""(.*)"" is in the cart")]
    public async Task GivenProductInCart(string name)
    {
        await ProductPage.AddProductToCartByNameAsync(name);
        Assert.That(await ProductPage.GetCartBadgeCountAsync(), Is.GreaterThan(0));
    }

    [When(@"User removes the product ""(.*)"" from the cart")]
    public async Task WhenUserRemovesProduct(string name)
    {
        await ProductPage.RemoveProductFromCartByNameAsync(name);
    }

    [When(@"User opens the product ""(.*)""")]
    public async Task WhenUserOpensProduct(string name)
    {
        await ProductPage.OpenProductDetailsByNameAsync(name);
    }

    [Then(@"The product details for ""(.*)"" are displayed")]
    public async Task ThenProductDetailsDisplayed(string name)
    {
        Assert.That(await ProductPage.IsProductDetailsDisplayedAsync(name), "Product details not displayed");
    }

    [When(@"User applies the filter ""(.*)""")]
    public async Task WhenUserAppliesFilter(string label)
    {
        await ProductPage.ApplyFilterByLabelAsync(label);
    }

    [Then("Products are sorted by increasing price")]
    public async Task ThenProductsSortedByPrice()
    {
        Assert.That(await ProductPage.AreProductsSortedByPriceAscendingAsync(), "Products are not sorted by increasing price");
    }
}
