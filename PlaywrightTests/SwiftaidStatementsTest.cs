using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;


namespace PlaywrightTests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class SwiftaidStatementsTest : PageTest
    {
        [Test, Description("Tests the contact widget on the statements site (statements.swiftaid.co.uk)")]
        public async Task ContactWidgetWorks()
        {
            using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true,
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            await page.GotoAsync("https://statements.swiftaid.co.uk/");

            // Decline cookies
            await page.GetByRole(AriaRole.Button, new() { Name = "Decline" }).ClickAsync();

            // Complete form
            var frameLocator = page.FrameLocator("#jsd-widget");
            await frameLocator.Locator("#help-button").ClickAsync();
            string currentDate = DateTime.Now.ToString("dd/MM/yy");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Summary" }).FillAsync($"Statements UI test {currentDate}");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Description" }).FillAsync($"Test {currentDate}");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Your contact e-mail" }).FillAsync("mike@streeva.com");
            await frameLocator.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();

            // Confirmation page
            await Expect(frameLocator.Locator("#confirmation-container")).ToContainTextAsync("We will respond via email as soon as we can 👍");
        }
    }
}