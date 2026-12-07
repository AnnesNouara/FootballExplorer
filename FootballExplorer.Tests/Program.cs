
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

await page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
{
    Name = "Football Explorer"
}).WaitForAsync();

Console.WriteLine("PASSED: Dashboard loaded successfully.");

// TEST 2: Teams
Console.WriteLine("\nTesting Teams page...");

await page.GotoAsync("http://localhost:5267/teams");

await page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
{
    Name = "Football Teams"
}).WaitForAsync();

await page.WaitForFunctionAsync(
    "() => document.querySelectorAll('select option').length > 1");

var teamsDropdown = page.Locator("select");

var teamsCompetitionId = await teamsDropdown
    .Locator("option")
    .Nth(1)
    .GetAttributeAsync("value");

if (!string.IsNullOrEmpty(teamsCompetitionId))
{
    await teamsDropdown.SelectOptionAsync(teamsCompetitionId);

    await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
    {
        Name = "View Teams"
    }).ClickAsync();

    try
    {
        await page.Locator(".team-item").First.WaitForAsync(
            new LocatorWaitForOptions { Timeout = 15000 });

        var teamCount = await page.Locator(".team-item").CountAsync();

        Console.WriteLine("PASSED: Teams loaded successfully.");
        Console.WriteLine("Teams displayed: " + teamCount);
    }
    catch (TimeoutException)
    {
        Console.WriteLine("FAILED: No teams appeared.");
    }
}
else
{
    Console.WriteLine("FAILED: No competition available.");
}

// TEST 3: Fixtures
Console.WriteLine("\nTesting Fixtures page...");

await page.GotoAsync("http://localhost:5267/fixtures");

await page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
{
    Name = "Fixtures & Results"
}).WaitForAsync();

await page.WaitForFunctionAsync(
    "() => document.querySelectorAll('select option').length > 1");

var fixturesDropdown = page.Locator("select");

var fixturesCompetitionId = await fixturesDropdown
    .Locator("option")
    .Nth(1)
    .GetAttributeAsync("value");

if (!string.IsNullOrEmpty(fixturesCompetitionId))
{
    await fixturesDropdown.SelectOptionAsync(fixturesCompetitionId);

    await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
    {
        Name = "View Matches"
    }).ClickAsync();

    try
    {
        await page.Locator(".match-item").First.WaitForAsync(
            new LocatorWaitForOptions { Timeout = 15000 });

        var allMatches = page.Locator(".match-item");
        var allCount = await allMatches.CountAsync();

        Console.WriteLine("PASSED: Matches loaded successfully.");
        Console.WriteLine("Matches displayed: " + allCount);

        // Upcoming filter
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
        {
            Name = "Upcoming"
        }).ClickAsync();

        var upcomingCount = await allMatches.CountAsync();

        Console.WriteLine("PASSED: Upcoming filter clicked.");
        Console.WriteLine("Upcoming matches displayed: " + upcomingCount);

        // Finished filter
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
        {
            Name = "Finished"
        }).ClickAsync();

        var finishedCount = await allMatches.CountAsync();

        Console.WriteLine("PASSED: Finished filter clicked.");
        Console.WriteLine("Finished matches displayed: " + finishedCount);

        // All filter
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
        {
            Name = "All",
            Exact = true
        }).ClickAsync();

        var restoredCount = await allMatches.CountAsync();

        if (restoredCount == allCount)
        {
            Console.WriteLine("PASSED: All filter restored the matches.");
        }
        else
        {
            Console.WriteLine("FAILED: All filter did not restore matches.");
        }
    }
    catch (TimeoutException)
    {
        Console.WriteLine("FAILED: No matches appeared.");
    }
}
else
{
    Console.WriteLine("FAILED: No competition available.");
}

// TEST 4: Standings
Console.WriteLine("\nTesting Standings page...");

await page.GotoAsync("http://localhost:5267/standings");

await page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
{
    Name = "League Standings"
}).WaitForAsync();

await page.WaitForFunctionAsync(
    "() => document.querySelectorAll('select option').length > 1");

var standingsDropdown = page.Locator("select");

var standingsCompetitionId = await standingsDropdown
    .Locator("option")
    .Nth(1)
    .GetAttributeAsync("value");

if (!string.IsNullOrEmpty(standingsCompetitionId))
{
    await standingsDropdown.SelectOptionAsync(standingsCompetitionId);

    await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions
    {
        Name = "View Standings"
    }).ClickAsync();

    try
    {
        // Wait for league table rows
        await page.Locator("tbody tr").First.WaitForAsync(
            new LocatorWaitForOptions { Timeout = 15000 });

        var tableRows = page.Locator("tbody tr");

        var rowCount = await tableRows.CountAsync();

        var firstTeam = await tableRows.First.InnerTextAsync();

        Console.WriteLine("PASSED: League standings loaded successfully.");
        Console.WriteLine("Teams in table: " + rowCount);
        Console.WriteLine("First row: " + firstTeam);

        // Check table headings
        var positionHeading = await page.Locator("thead th")
            .First.InnerTextAsync();

        if (positionHeading == "Pos" && rowCount > 0)
        {
            Console.WriteLine("PASSED: League table contains positions and teams.");
        }
        else
        {
            Console.WriteLine("FAILED: League table is missing expected information.");
        }
    }
    catch (TimeoutException)
    {
        Console.WriteLine("FAILED: No league table appeared.");
        Console.WriteLine(await page.Locator("body").InnerTextAsync());
    }
}
else
{
    Console.WriteLine("FAILED: No competition available.");
}

Console.WriteLine("\nAll tests completed.");

await browser.CloseAsync();
