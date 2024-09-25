using Microsoft.Playwright;

public class PlaywrightSetup
{
    public async Task InitializeAsync()
    {
        playwright = await Playwright.CreateAsync();
        browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = false,
        });
        context = await browser.NewContextAsync();
        page = await context.NewPageAsync();
    }

    public IPage GetPage()
    {
        return page ?? throw new InvalidOperationException("Page is not initialized.");
    }

    public async ValueTask DisposeAsync()
    {
        if (page != null)
        {
            await page.CloseAsync();
        }

        if (context != null)
        {
            await context.CloseAsync();
        }

        if (browser != null)
        {
            await browser.CloseAsync();
        }

        if (playwright != null)
        {
            playwright.Dispose();
        }
    }

    private IPlaywright? playwright { get; set; }
    
    private IBrowser? browser;
    
    private IBrowserContext? context;
    
    private IPage? page;
}