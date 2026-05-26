using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;

public class ProductPage : BasePage
{
    private const string ProductsContainerSelector = ".inventory_list";
    private const string ProductItemSelector = ".inventory_item";
    private const string CartBadgeSelector = ".shopping_cart_badge";
    private const string ProductNameSelector = ".inventory_item_name";
    private const string ProductPriceSelector = ".inventory_item_price";
    private const string ProductDetailsNameSelector = ".inventory_details_name";
    private const string SortSelectSelector = ".product_sort_container";

    public ProductPage(IPage page) : base(page) { }

    public Task WaitForProductsAsync() => WaitForSelectorAsync(ProductsContainerSelector);

    public async Task<bool> IsProductsGridDisplayedAsync()
    {
        // Use the container selector first to avoid Playwright strict-mode errors when multiple items exist.
        if (await IsVisibleAsync(ProductsContainerSelector))
            return true;

        // Fallback: check that at least one product item exists
        var items = Page.Locator(ProductItemSelector);
        return await items.CountAsync() > 0;
    }

    public Task AddProductToCartByNameAsync(string name)
    {
        // Select inventory item by visible name and click its Add to cart button
        var locator = Page.Locator($"{ProductItemSelector}:has-text(\"{name}\") button");
        return locator.ClickAsync();
    }

    public Task RemoveProductFromCartByNameAsync(string name)
    {
        var locator = Page.Locator($"{ProductItemSelector}:has-text(\"{name}\") button");
        return locator.ClickAsync();
    }

    public async Task<int> GetCartBadgeCountAsync()
    {
        if (!await IsVisibleAsync(CartBadgeSelector))
            return 0;

        var text = await GetTextAsync(CartBadgeSelector);
        if (int.TryParse(text, out var n)) return n;
        return 0;
    }

    public Task OpenProductDetailsByNameAsync(string name)
    {
        var locator = Page.Locator($"{ProductItemSelector}:has-text(\"{name}\") {ProductNameSelector}");
        return locator.ClickAsync();
    }

    public async Task<bool> IsProductDetailsDisplayedAsync(string name)
    {
        if (!await IsVisibleAsync(ProductDetailsNameSelector)) return false;
        var text = await GetTextAsync(ProductDetailsNameSelector);
        return string.Equals(text?.Trim(), name?.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    public Task ApplyFilterByLabelAsync(string label)
    {
        return SelectByTextAsync(SortSelectSelector, label);
    }

    public async Task<bool> AreProductsSortedByPriceAscendingAsync()
    {
        var priceLocators = Page.Locator(ProductPriceSelector);
        var texts = await priceLocators.AllInnerTextsAsync();
        var prices = texts
            .Select(t => decimal.TryParse(t.Replace("$", ""), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : decimal.MaxValue)
            .ToArray();

        for (int i = 1; i < prices.Length; i++)
        {
            if (prices[i] < prices[i - 1]) return false;
        }
        return true;
    }
}

