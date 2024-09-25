using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;


namespace PlaywrightTests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class SwiftaidWwwTest : PageTest
    {
        [Test, Description("Tests the contact page on the www site (www.swiftaid.co.uk/contact)")]
        public async Task ContactPageWorks()
        {
            using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true,
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            await page.GotoAsync("https://www.swiftaid.co.uk/contact/");

            // Decline cookies
            await page.GetByRole(AriaRole.Button, new() { Name = "Decline" }).ClickAsync();

            // Complete form
            string currentDate = DateTime.Now.ToString("dd/MM/yy");
            await page.GetByPlaceholder("Your name").FillAsync("Michael Watts");
            await page.GetByPlaceholder("Your email address").FillAsync("mike@streeva.com");
            await page.GetByPlaceholder("A brief summary about your").FillAsync($"Www contact page test {currentDate}");

            string morningOrAfternoon = DateTime.Now.Hour < 12 ? "Morning" : "Afternoon";
            await page.GetByPlaceholder("Please include as much").FillAsync($"{morningOrAfternoon} test: {currentDate}\n\nHi! 👋");
            await page.GetByText("Include data about your").ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();

            // Confirmation page
            await page.WaitForURLAsync("https://www.swiftaid.co.uk/contact/sent/");
            await Expect(page.Locator("h4")).ToContainTextAsync("Thank you, we'll get back to you as soon as possible");
        }

        [Test, Ignore("Developing"), Description("Tests the form on the manage-account/something-else page on the www site (www.swiftaid.co.uk/donors/manage-account/something-else/)")]
        public async Task ManageAccountSomethingElseFormWorks()
        {
            using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            await page.GotoAsync("https://www.swiftaid.co.uk/donors/manage-account/something-else/");

            // Decline cookies
            await page.GetByRole(AriaRole.Button, new() { Name = "Decline" }).ClickAsync();

            // Complete form
            string currentDate = DateTime.Now.ToString("dd/MM/yy");
            await page.GetByPlaceholder("Your name").FillAsync("Michael Watts");
            await page.GetByPlaceholder("Your email address").FillAsync("mike@streeva.com");
            await page.GetByPlaceholder("A brief summary about your message").FillAsync($"Www manage-account/something-else form test {currentDate}");
            await page.GetByPlaceholder("Please include as much information as possible").FillAsync($"Test {currentDate}");
            // TODO: this is a checkbox, need to find a way to check it
            await page.GetByRole(AriaRole.Checkbox, new() { Name = "recordWebInfoConsent" }).CheckAsync();
            await page.WaitForTimeoutAsync(10000);

            // Confirmation page
            // TODO: Update this to use the correct URL
            await page.WaitForURLAsync("https://www.swiftaid.co.uk/contact/sent/");
            await Expect(page.Locator("h4")).ToContainTextAsync("Thank you, we'll get back to you as soon as possible");
        }


        [Test, Ignore("Skipping while developing")]
        public async Task NoConsoleErrors()
        {
            var consoleMessages = new List<IConsoleMessage>();

            Page.Console += (_, e) => consoleMessages.Add(e);

            await Page.GotoAsync("https://www.swiftaid.co.uk/");

            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            var errorMessages = consoleMessages
                .Where(m => m.Type == "error")
                .ToList();

            Assert.IsEmpty(errorMessages, $"Console errors found: {string.Join("\n", errorMessages.Select(e => e.Text))}");
        }

        [Test, Ignore("Skipping while developing")]
        public async Task DonorNoConsoleErrors()
        {
            var consoleMessages = new List<IConsoleMessage>();

            Page.Console += (_, e) => consoleMessages.Add(e);

            await Page.GotoAsync("https://donor.swiftaid.co.uk/");

            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            var errorMessages = consoleMessages
                .Where(m => m.Type == "error")
                .ToList();

            Assert.IsEmpty(errorMessages, $"Console errors found: {string.Join("\n", errorMessages.Select(e => e.Text))}");
        }
    }
}