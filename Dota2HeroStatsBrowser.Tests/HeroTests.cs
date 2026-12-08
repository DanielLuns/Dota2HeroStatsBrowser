using System.Text.Json;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Dota2HeroStatsBrowser.Tests;

[TestFixture]
public class HeroTests : PageTest
{
    private string baseUrl = Environment.GetEnvironmentVariable("BASE_URL") ?? "http://localhost:5192";

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions { BaseURL = baseUrl };
    }

    [SetUp]
    public async Task SetUpRoutes()
    {
        Assertions.SetDefaultExpectTimeout(15000);
        await Page.RouteAsync("**/cdn.cloudflare.steamstatic.com/**", route => route.AbortAsync());
        await MockHeroApi(200, BuildHeroJson());
    }

    private async Task MockHeroApi(int status, string body)
    {
        await Page.RouteAsync("**/api/heroStats", route => route.FulfillAsync(new RouteFulfillOptions
        {
            Status = status,
            ContentType = "application/json",
            Headers = new Dictionary<string, string> { { "access-control-allow-origin", "*" } },
            Body = body
        }));
    }

    private static Dictionary<string, object> MakeHero(int id, string name, string attr, string attackType, int picks, int wins)
    {
        var hero = new Dictionary<string, object>
        {
            { "id", id },
            { "localized_name", name },
            { "primary_attr", attr },
            { "attack_type", attackType },
            { "roles", new string[] { "Carry" } },
            { "img", "/apps/dota2/images/dota_react/heroes/" + id + ".png?" },
            { "base_health", 120 },
            { "base_mana", 75 },
            { "base_armor", 2 },
            { "base_attack_min", 29 },
            { "base_attack_max", 33 },
            { "move_speed", 310 },
            { "attack_range", 150 }
        };

        for (int i = 1; i <= 8; i++)
        {
            hero[i + "_pick"] = picks;
            hero[i + "_win"] = wins;
        }
        return hero;
    }

    private static string BuildHeroJson()
    {
        var heroes = new List<Dictionary<string, object>>
        {
            MakeHero(1, "Anti-Mage", "agi", "Melee", 1000, 500),
            MakeHero(2, "Axe", "str", "Melee", 1000, 550),
            MakeHero(5, "Crystal Maiden", "int", "Ranged", 1000, 450)
        };

        return JsonSerializer.Serialize(heroes);
    }

    [Test]
    public async Task Search_WithInvalidCharacters_ShowsError()
    {
        await Page.GotoAsync("/heroes");
        await Page.GetByPlaceholder("Search hero name").FillAsync("ax3");
        await Expect(Page.Locator(".text-danger")).ToContainTextAsync("Search can only contain");
    }
    [Test]
    public async Task Search_WithHyphen_FiltersWithoutError()
    {
        await Page.GotoAsync("/heroes");
        await Page.GetByPlaceholder("Search hero name").FillAsync("anti-mage");
        await Expect(Page.Locator(".text-danger")).ToHaveCountAsync(0);
        await Expect(Page.Locator("tbody tr")).ToHaveCountAsync(1);
        await Expect(Page.Locator("tbody tr")).ToContainTextAsync("Anti-Mage");
    }
    [Test]
    public async Task unknownHeroId_ShowsError()
    {
        
        await Page.GotoAsync("/hero/9999");
        await Expect(Page.GetByText("Hero not found")).ToBeVisibleAsync();
    }
    [Test]
    public async Task ApiFailure_ShowsError()
    {
        await MockHeroApi(500, "Internal Server Error");
        await Page.GotoAsync("/heroes");
        await Expect(Page.Locator(".alert-danger")).ToContainTextAsync("Could not reach the OpenDota API");
    }

    [Test]
    public async Task ClickingWinRate_ShowsBestHeroFirst()
    {
        await Page.GotoAsync("/heroes");
        await Page.Locator("th", new() { HasText = "Win rate" }).ClickAsync();
        await Expect(Page.Locator("tbody tr").First).ToContainTextAsync("Axe");
    }
}