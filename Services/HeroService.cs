using System.Net.Http.Json;
using Dota2HeroStatsBrowser.Models;

namespace Dota2HeroStatsBrowser.Services;

public class HeroService
{
    private readonly HttpClient _http;
    private List<Hero>? _heroes;

    public HeroService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Hero>> GetHeroesAsync()
    {
        if (_heroes == null)
        {
            _heroes = await _http.GetFromJsonAsync<List<Hero>>("https://api.opendota.com/api/heroStats");
        }
        return _heroes ?? new List<Hero>();
    }
}