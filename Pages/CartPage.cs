using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;

public class CartPage : BasePage
{
    private const string CartLinkSelector = ".shopping_cart_link";
    private const string CartItemSelector = ".cart_item";
    private const string CartItemNameSelector = ".inventory_item_name";
    private const string RemoveButtonSelector = "button[data-test='remove-sauce-labs-backpack'], button[data-test^='remove-'], button:has-text('Remove')";
    private const string CheckoutButtonSelector = "#checkout";
    private const string FirstNameSelector = "#first-name";
    private const string LastNameSelector = "#last-name";
    private const string PostalCodeSelector = "#postal-code";
    private const string ContinueButtonSelector = "#continue";
    private const string FinishButtonSelector = "#finish";
    private const string OrderCompleteSelector = ".complete-header";

    public CartPage(IPage page) : base(page) { }

    public Task OpenCartAsync() => ClickAsync(CartLinkSelector);

    public async Task<bool> IsCartEmptyAsync()
    {
        // If no cart items visible, cart is empty
        return !(await IsVisibleAsync(CartItemSelector));
    }

    public async Task<IReadOnlyList<string>> GetCartItemNamesAsync()
    {
        var loc = Page.Locator(CartItemSelector).Locator(CartItemNameSelector);
        var count = await loc.CountAsync();
        var names = new List<string>();
        for (int i = 0; i < count; i++)
        {
            names.Add((await loc.Nth(i).InnerTextAsync()).Trim());
        }
        return names;
    }

    public async Task<bool> CartContainsAsync(string name)
    {
        var names = await GetCartItemNamesAsync();
        return names.Any(n => n.Trim().Equals(name.Trim(), System.StringComparison.OrdinalIgnoreCase));
    }

    public Task RemoveProductFromCartByNameAsync(string name)
    {
        // Find the cart item row that contains the product name and click its Remove button
        var locator = Page.Locator($"{CartItemSelector}:has-text('{name}') button:has-text('Remove')");
        return locator.ClickAsync();
    }

    public Task ProceedToCheckoutAsync() => ClickAsync(CheckoutButtonSelector);

    public async Task ProvideCheckoutInformationAsync(string firstName, string lastName, string postalCode)
    {
        await FillAsync(FirstNameSelector, firstName ?? string.Empty);
        await FillAsync(LastNameSelector, lastName ?? string.Empty);
        await FillAsync(PostalCodeSelector, postalCode ?? string.Empty);
        await ClickAsync(ContinueButtonSelector);
    }

    public Task FinishCheckoutAsync() => ClickAsync(FinishButtonSelector);

    public Task<bool> IsOrderConfirmationDisplayedAsync() => IsVisibleAsync(OrderCompleteSelector);
}

