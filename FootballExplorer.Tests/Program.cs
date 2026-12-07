
using Microsoft.Playwright;

using var playwright = await Playwright.CreateAsync();

await using var browser = await playwright.Chromium.LaunchAsync(
    new BrowserTypeLaunchOptions
    {
        Headless = true
    });

var page = await browser.NewPageAsync();

page.PageError += (_, error) =>
{
    Console.WriteLine("BROWSER ERROR: " + error);
};

page.Console += (_, message) =>
{
    if (message.Type == "error")
    {
        Console.WriteLine("CONSOLE ERROR: " + message.Text);
    }
};

Console.WriteLine("Opening FootballExplorer...");

await page.GotoAsync("http://localhost:5267");

await page.WaitForTimeoutAsync(5000);

var errorVisible = await page.Locator("#blazor-error-ui").IsVisibleAsync();

var heading = await page.Locator("h1").First.InnerTextAsync();

Console.WriteLine("Dashboard heading: " + heading);

if (errorVisible)
{
    Console.WriteLine("Test failed: Blazor encountered an error.");
}
else
{
    Console.WriteLine("Test passed: Dashboard loaded without errors.");
    }
