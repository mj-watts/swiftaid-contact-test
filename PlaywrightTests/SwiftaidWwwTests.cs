using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;


namespace PlaywrightTests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class SwiftaidWwwTests : PageTest
    {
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