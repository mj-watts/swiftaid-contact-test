using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;


namespace PlaywrightTests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class SwiftaidContactFormTests : PageTest
    {
        [SetUp]
        public async Task SetUp()
        {
            playwrightSetup = new PlaywrightSetup();
            await playwrightSetup.InitializeAsync();
            page = playwrightSetup?.GetPage() ?? throw new InvalidOperationException("Playwright page is not initialized.");
        }

        [Test, Description("Tests the contact page on the www site")]
        public async Task WwwContactForm_CompletesAndSubmitsForm_RedirectsToConfirmationPage()
        {
            await page.GotoAsync("https://www.swiftaid.co.uk/contact/");

            // Decline cookies
            await page.GetByRole(AriaRole.Button, new() { Name = "Decline" }).ClickAsync();

            // Complete form
            string currentDate = DateTime.Now.ToString("dd/MM/yy");
            await page.GetByPlaceholder("Your name").FillAsync(Name);
            await page.GetByPlaceholder("Your email address").FillAsync(Email);
            await page.GetByPlaceholder("A brief summary about your").FillAsync(GetTestSummary("www contact page"));

            string morningOrAfternoon = DateTime.Now.Hour < 12 ? "Morning" : "Afternoon";
            await page.GetByPlaceholder("Please include as much").FillAsync(GetGreeting());
            await page.GetByText("Include data about your").ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();

            // Confirmation page
            await page.WaitForURLAsync("https://www.swiftaid.co.uk/contact/sent/");
            await Expect(page.Locator("h4")).ToContainTextAsync("Thank you, we'll get back to you as soon as possible");
        }

        [Test, Description("Tests the form on the manage-account/something-else page on the www site")]
        public async Task WwwManageAccountSomethingElseForm_CompletesAndSubmitsForm_RedirectsToConfirmationPage()
        {
            await page.GotoAsync("https://www.swiftaid.co.uk/donors/manage-account/something-else/");

            // Decline cookies
            await page.GetByRole(AriaRole.Button, new() { Name = "Decline" }).ClickAsync();

            // Complete form
            string currentDate = DateTime.Now.ToString("dd/MM/yy");
            await page.GetByPlaceholder("Your name").FillAsync(Name);
            await page.GetByPlaceholder("Your email address").FillAsync(Email);
            await page.GetByPlaceholder("A brief summary about your message").FillAsync(GetTestSummary("www manage-account/something-else form"));
            await page.GetByPlaceholder("Please include as much information as possible").FillAsync(GetTestDescription);
            await page.GetByText("Include data about your").ClickAsync();
            await page.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();

            // Confirmation page
            await page.WaitForURLAsync("https://www.swiftaid.co.uk/donors/manage-account/something-else/sent/");
            await Expect(page.Locator("h4")).ToContainTextAsync("Thank you, we'll get back to you as soon as possible");
        }

        [Test, Description("Tests the contact widget on the donor site")]
        public async Task DonorUiContactWidget_CompletesAndSubmitsForm_ShowsConfirmationMessage()
        {
            await page.GotoAsync("https://donor.swiftaid.co.uk/manage-account/");

            // Decline cookies
            await page.GetByRole(AriaRole.Button, new() { Name = "Decline" }).ClickAsync();

            // Complete form
            var frameLocator = page.FrameLocator("#jsd-widget");
            await frameLocator.Locator("#help-button").ClickAsync();
            string currentDate = DateTime.Now.ToString("dd/MM/yy");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Summary" }).FillAsync($"[TEST] Donor UI help widget {currentDate}");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Description" }).FillAsync($"Test {currentDate}");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Your contact e-mail" }).FillAsync("test@example.com");
            await frameLocator.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();

            // Confirmation page
            await Expect(frameLocator.Locator("#confirmation-container")).ToContainTextAsync("We will respond via email as soon as we can 👍");
        }

        [Test, Description("Tests the contact widget on the charity site")]
        public async Task CharityUiContactWidget_CompletesAndSubmitsForm_ShowsConfirmationMessage()
        {
            await page.GotoAsync("https://charity.swiftaid.co.uk");

            // Decline cookies
            await page.GetByRole(AriaRole.Button, new() { Name = "Decline" }).ClickAsync();

            // Complete form
            var frameLocator = page.FrameLocator("#jsd-widget");
            await frameLocator.Locator("#help-button").ClickAsync();
            string currentDate = DateTime.Now.ToString("dd/MM/yy");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Summary" }).FillAsync($"[TEST] Charity UI help widget {currentDate}");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Description" }).FillAsync($"Test {currentDate}");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Your contact e-mail" }).FillAsync("test@example.com");
            await frameLocator.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();

            // Confirmation page
            await Expect(frameLocator.Locator("#confirmation-container")).ToContainTextAsync("We will respond via email as soon as we can 👍");
        }

        [Test, Description("Tests the contact widget on the signup site")]
        public async Task SignUpUiContactWidget_CompletesAndSubmitsForm_ShowsConfirmationMessage()
        {
            await page.GotoAsync("https://signup.swiftaid.co.uk");

            // Decline cookies
            await page.GetByRole(AriaRole.Button, new() { Name = "Decline" }).ClickAsync();

            // Complete form
            var frameLocator = page.FrameLocator("#jsd-widget");
            await frameLocator.Locator("#help-button").ClickAsync();
            string currentDate = DateTime.Now.ToString("dd/MM/yy");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Summary" }).FillAsync($"[TEST] Signup UI help widget {currentDate}");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Description" }).FillAsync($"Test {currentDate}");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Your contact e-mail" }).FillAsync("test@example.com");
            await frameLocator.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();

            // Confirmation page
            await Expect(frameLocator.Locator("#confirmation-container")).ToContainTextAsync("We will respond via email as soon as we can 👍");
        }

        [Test, Description("Tests the contact widget on the statements site")]
        public async Task StatementsUiContactWidget_CompletesAndSubmitsForm_ShowsConfirmationMessage()
        {
            await page.GotoAsync("https://statements.swiftaid.co.uk");

            // Decline cookies
            await page.GetByRole(AriaRole.Button, new() { Name = "Decline" }).ClickAsync();

            // Complete form
            var frameLocator = page.FrameLocator("#jsd-widget");
            await frameLocator.Locator("#help-button").ClickAsync();
            string currentDate = DateTime.Now.ToString("dd/MM/yy");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Summary" }).FillAsync($"[TEST] Statements UI help widget {currentDate}");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Description" }).FillAsync($"Test {currentDate}");
            await frameLocator.GetByRole(AriaRole.Textbox, new() { Name = "Your contact e-mail" }).FillAsync("test@example.com");
            await frameLocator.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();

            // Confirmation page
            await Expect(frameLocator.Locator("#confirmation-container")).ToContainTextAsync("We will respond via email as soon as we can 👍");
        }

        [TearDown]
        public async Task TearDown()
        {
            if (playwrightSetup != null)
            {
                await playwrightSetup.DisposeAsync();
            }
        }

        private PlaywrightSetup? playwrightSetup;

        private IPage page;

        private static string GetGreeting()
        {
            string morningOrAfternoon = DateTime.Now.Hour < 12 ? "Morning" : "Afternoon";
            return $"{morningOrAfternoon} test: {FormattedDate}\n\nHi! 👋";
        }

        private static string FormattedDate = DateTime.Now.ToString("dd/MM/yy");

        private static string GetTestSummary(string msg)
        {
            return $"[TEST] {msg} {FormattedDate}";
        }

        private static string GetTestDescription = $"Test {FormattedDate}";

        private static string Email = "test@example.com";

        private static string Name = "Testbot";
    }
}