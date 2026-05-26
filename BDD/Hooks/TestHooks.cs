using Microsoft.Playwright;
using Reqnroll;
using Allure.Net.Commons;
using System;
using System.Threading.Tasks;
using System.IO;

[Binding]
public class TestHooks
{
    private readonly ScenarioContext _ctx;
    private IBrowserContext _context;
    private IBrowser _browser;
    private IPlaywright _pw;


    public TestHooks(ScenarioContext ctx){_ctx=ctx;}

    [BeforeScenario]
    public async Task Setup()
    {
        // Set custom browsers path so Playwright downloads/uses browsers from the repository folder
        Environment.SetEnvironmentVariable(
            "PLAYWRIGHT_BROWSERS_PATH",
            Path.Combine(Directory.GetCurrentDirectory(), "Browsers/ms-playwright")
        );
        _pw=await Playwright.CreateAsync();
        _browser=await _pw.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "chrome", Headless = false, Args = new[] { "--start-maximized" } });
        _context =await _browser.NewContextAsync();
        await _context.Tracing.StartAsync(new(){Screenshots=true,Snapshots=true,Sources=true});
        var page=await _context.NewPageAsync();
        _ctx["PAGE"]=page;
        // Navigate to the application under test
        await page.GotoAsync("https://www.saucedemo.com/");
    }

    [AfterScenario]
    public async Task TearDown(){
        // Safely handle scenarios where Setup failed and "PAGE" was never added to the ScenarioContext
        _ctx.TryGetValue("PAGE", out var pageObj);
        var page = pageObj as IPage;
        var name = (_ctx?.ScenarioInfo?.Title ?? "scenario").Replace(" ", "_");

        try
        {
            if (_ctx.TestError != null && page != null)
            {
                var ss = $"Reports/Evidence/screenshots/{name}.png";
                try { await page.ScreenshotAsync(new() { Path = ss }); } catch { /* ignore screenshot errors */ }

                if (File.Exists(ss))
                {
                    var bytes = await File.ReadAllBytesAsync(ss);
                    AllureLifecycle.Instance.UpdateTestCase(x =>
                    {
                        x.attachments.Add(new Attachment
                        {
                            name = "Screenshot",
                            type = "image/png",
                            source = ss
                        });
                    });
                }

                // Save page HTML and URL for diagnostics
                try
                {
                    var logsDir = Path.Combine("Reports", "Evidence", "logs");
                    Directory.CreateDirectory(logsDir);
                    var htmlPath = Path.Combine(logsDir, name + ".html");
                    var urlPath = Path.Combine(logsDir, name + ".url.txt");

                    var content = await page.ContentAsync();
                    await File.WriteAllTextAsync(htmlPath, content);

                    var currentUrl = page.Url;
                    await File.WriteAllTextAsync(urlPath, currentUrl);

                    if (File.Exists(htmlPath))
                    {
                        AllureLifecycle.Instance.UpdateTestCase(x =>
                        {
                            x.attachments.Add(new Attachment
                            {
                                name = "Page HTML",
                                type = "text/html",
                                source = htmlPath
                            });
                        });
                    }

                    if (File.Exists(urlPath))
                    {
                        AllureLifecycle.Instance.UpdateTestCase(x =>
                        {
                            x.attachments.Add(new Attachment
                            {
                                name = "Page URL",
                                type = "text/plain",
                                source = urlPath
                            });
                        });
                    }
                }
                catch { /* ignore logging errors */ }

                var trace = $"Reports/Evidence/traces/{name}.zip";
                try { if (_context != null) await _context.Tracing.StopAsync(new() { Path = trace }); } catch { /* ignore tracing stop errors */ }

                if (File.Exists(trace))
                {
                    var bytes = await File.ReadAllBytesAsync(trace);
                    AllureLifecycle.Instance.UpdateTestCase(x =>
                    {
                        x.attachments.Add(new Attachment
                        {
                            name = "Trace",
                            type = "application/zip",
                            source = trace
                        });
                    });
                }
            }
            else
            {
                // Try stopping tracing if it exists (ignore failures)
                if (_context != null)
                {
                    try { await _context.Tracing.StopAsync(); } catch { }
                }
            }
        }
        finally
        {
            // Close resources if they were initialized
            if (_context != null)
            {
                try { await _context.CloseAsync(); } catch { }
            }

            if (_browser != null)
            {
                try { await _browser.CloseAsync(); } catch { }
            }

            if (_pw != null)
            {
                try { _pw.Dispose(); } catch { }
            }
        }
    }
}
