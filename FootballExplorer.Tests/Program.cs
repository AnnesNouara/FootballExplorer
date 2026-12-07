using Microsoft.Playwright;

using var playwright = await Playwright.CreateAsync();

await using var browser = await playwright.Chromium.LaunchAsync(
    new BrowserTypeLaunchOptions
    {
        Headless = true
    });

var page = await browser.NewPageAsync();

// Display browser errors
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

// TEST 1: Dashboard
Console.WriteLine("\nTesting Dashboard...");

await page.GotoAsync("http://localhost:5267");

await page.WaitForTimeoutAsync(3000);

var dashboardError = await page.Locator("#blazor-error-ui").IsVisibleAsync();

var dashboardHeading = await page.Locator("h1").First.InnerTextAsync();

Console.WriteLine("Dashboard heading: " + dashboardHeading);

if (!dashboardError && dashboardHeading.Contains("Football Explorer"))
{
    Console.WriteLine("PASSED: Dashboard loaded successfully.");
}
else
{
    Console.WriteLine("FAILED: Dashboard encountered an error.");
}

// TEST 2: Teams
Console.WriteLine("\nTesting Teams page...");

await page.GotoAsync("http://localhost:5267/teams");

await page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
{
    Name = "Football Teams"
}).WaitForAsync();

await page.WaitForTimeoutAsync(3000);

var teamsError = await page.Locator("#blazor-error-ui").IsVisibleAsync();

var competitionDropdown = page.Locator("select");

var optionCount = await competitionDropdown.Locator("option").CountAsync();

if (!teamsError && optionCount > 1)
{
    Console.WriteLine("PASSED: Teams page loaded and competitions are available.");
}
else
{
    Console.WriteLine("FAILED: Teams page did not load correctly.");
}

// TEST 3: Fixtures
Console.WriteLine("\nTesting Fixtures page...");

await page.GotoAsync("http://localhost:5267/fixtures");

await page.WaitForTimeoutAsync(3000);

var fixturesError = await page.Locator("#blazor-error-ui").IsVisibleAsync();

if (!fixturesError && await page.Locator("select").CountAsync() > 0)
{
    Console.WriteLine("PASSED: Fixtures page loaded successfully.");
}
else
{
    Console.WriteLine("FAILED: Fixtures page did not load correctly.");
}

// TEST 4: Standings
Console.WriteLine("\nTesting Standings page...");

await page.GotoAsync("http://localhost:5267/standings");

await page.WaitForTimeoutAsync(3000);

var standingsError = await page.Locator("#blazor-error-ui").IsVisibleAsync();

if (!standingsError && await page.Locator("select").CountAsync() > 0)
{
    Console.WriteLine("PASSED: Standings page loaded successfully.");
}
else
{
    Console.WriteLine("FAILED: Standings page did not load correctly.");
}

Console.WriteLine("\nAll tests completed.");

await browser.CloseAsync();