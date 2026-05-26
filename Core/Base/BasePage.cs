using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

public abstract class BasePage
{
    protected readonly IPage Page;

    protected BasePage(IPage page)
    {
        Page = page;
    }

    // =========================================
    // ✅ NAVIGATION METHODS
    // =========================================

    protected async Task NavigateAsync(string url)
        => await Page.GotoAsync(url);

    protected string GetCurrentUrl()
        => Page.Url;

    // =========================================
    // ✅ BASIC ELEMENT ACTIONS
    // =========================================

    protected async Task ClickAsync(string selector)
        => await Page.Locator(selector).ClickAsync();

    protected async Task FillAsync(string selector, string value)
        => await Page.Locator(selector).FillAsync(value);

    protected async Task<string> GetTextAsync(string selector)
        => await Page.Locator(selector).InnerTextAsync();

    protected async Task<bool> IsVisibleAsync(string selector)
        => await Page.Locator(selector).IsVisibleAsync();

    // =========================================
    // ✅ WAIT UTILITIES
    // =========================================

    protected async Task WaitForSelectorAsync(string selector)
        => await Page.Locator(selector).WaitForAsync();

    protected async Task WaitForPageLoadAsync()
        => await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

    // =========================================
    // ✅ GETBY LOCATOR HELPERS (Playwright Best Practice)
    // =========================================

    protected ILocator GetByText(string text)
        => Page.GetByText(text);

    protected ILocator GetByRole(AriaRole role, string name)
        => Page.GetByRole(role, new() { Name = name });

    protected ILocator GetByPlaceholder(string placeholder)
        => Page.GetByPlaceholder(placeholder);

    protected ILocator GetByLabel(string label)
        => Page.GetByLabel(label);

    protected ILocator GetByTestId(string testId)
        => Page.GetByTestId(testId);

    protected ILocator GetByTitle(string title)
        => Page.GetByTitle(title);

    // =========================================
    // ✅ GETBY ACTION WRAPPERS
    // =========================================

    protected async Task ClickByTextAsync(string text)
        => await GetByText(text).ClickAsync();

    protected async Task ClickByRoleAsync(AriaRole role, string name)
        => await GetByRole(role, name).ClickAsync();

    protected async Task FillByPlaceholderAsync(string placeholder, string value)
        => await GetByPlaceholder(placeholder).FillAsync(value);

    // =========================================
    // ✅ WINDOW / TAB HANDLING
    // =========================================

    protected async Task<IPage> SwitchToNewTabAsync(ILocator locator)
    {
        var newPage = await Page.RunAndWaitForPopupAsync(() => locator.ClickAsync());
        return newPage;
    }

    // =========================================
    // ✅ ALERT / DIALOG HANDLING
    // =========================================

    protected void HandleAlert(string action, string? promptText = null)
    {
        Page.Dialog += async (_, dialog) =>
        {
            if (action.ToLower() == "accept")
                await dialog.AcceptAsync(promptText);
            else
                await dialog.DismissAsync();
        };
    }

    // =========================================
    // ✅ CHECKBOX HANDLING 
    // =========================================

    protected async Task CheckCheckboxAsync(string selector)
    {
        var checkbox = Page.Locator(selector);

        if (!await checkbox.IsCheckedAsync())
            await checkbox.CheckAsync();
    }

    protected async Task UncheckCheckboxAsync(string selector)
    {
        var checkbox = Page.Locator(selector);

        if (await checkbox.IsCheckedAsync())
            await checkbox.UncheckAsync();
    }

    // =========================================
    // ✅ DROPDOWN HANDLING
    // =========================================

    protected async Task SelectByIndexAsync(string selector, int index)
    {
        await Page.Locator(selector).SelectOptionAsync(new SelectOptionValue
        {
            Index = index
        });
    }

    protected async Task SelectByTextAsync(string selector, string text)
    {
        await Page.Locator(selector).SelectOptionAsync(new SelectOptionValue
        {
            Label = text
        });
    }

    protected async Task SelectByValueAsync(string selector, string value)
    {
        await Page.Locator(selector).SelectOptionAsync(value);
    }

    // =========================================
    // ✅ SCROLL / HOVER
    // =========================================

    protected async Task ScrollIntoViewAsync(string selector)
        => await Page.Locator(selector).ScrollIntoViewIfNeededAsync();

    protected async Task HoverAsync(string selector)
        => await Page.Locator(selector).HoverAsync();

    // =========================================
    // ✅ FILE UPLOAD
    // =========================================

    protected async Task UploadFileAsync(string selector, string filePath)
        => await Page.SetInputFilesAsync(selector, filePath);

    // =========================================
    // ✅ IFRAME HANDLING
    // =========================================

    protected IFrameLocator Frame(string selector)
        => Page.FrameLocator(selector);

    // =========================================
    // ✅ RETRY UTILITY (ADVANCED)
    // =========================================

    protected async Task RetryAsync(Func<Task> action, int retryCount = 2)
    {
        for (int i = 0; i <= retryCount; i++)
        {
            try
            {
                await action();
                break;
            }
            catch
            {
                if (i == retryCount) throw;
            }
        }
    }
}