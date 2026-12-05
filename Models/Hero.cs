using System.Text.Json.Serialization;

namespace Dota2HeroStatsBrowser.Models;

public class Hero
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("localized_name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("primary_attr")]
    public string PrimaryAttr { get; set; } = "";

    [JsonPropertyName("attack_type")]
    public string AttackType { get; set; } = "";

    [JsonPropertyName("roles")]
    public List<string> Roles { get; set; } = new List<string>();

    [JsonPropertyName("img")]
    public string Img { get; set; } = "";

    [JsonPropertyName("base_health")] public int BaseHealth { get; set; }
    [JsonPropertyName("base_mana")] public int BaseMana { get; set; }
    [JsonPropertyName("base_armor")] public double BaseArmor { get; set; }
    [JsonPropertyName("base_attack_min")] public int AttackMin { get; set; }
    [JsonPropertyName("base_attack_max")] public int AttackMax { get; set; }
    [JsonPropertyName("move_speed")] public int MoveSpeed { get; set; }
    [JsonPropertyName("attack_range")] public int AttackRange { get; set; }

    [JsonPropertyName("1_pick")] public int Pick1 { get; set; }
    [JsonPropertyName("1_win")] public int Win1 { get; set; }
    [JsonPropertyName("2_pick")] public int Pick2 { get; set; }
    [JsonPropertyName("2_win")] public int Win2 { get; set; }
    [JsonPropertyName("3_pick")] public int Pick3 { get; set; }
    [JsonPropertyName("3_win")] public int Win3 { get; set; }
    [JsonPropertyName("4_pick")] public int Pick4 { get; set; }
    [JsonPropertyName("4_win")] public int Win4 { get; set; }
    [JsonPropertyName("5_pick")] public int Pick5 { get; set; }
    [JsonPropertyName("5_win")] public int Win5 { get; set; }
    [JsonPropertyName("6_pick")] public int Pick6 { get; set; }
    [JsonPropertyName("6_win")] public int Win6 { get; set; }
    [JsonPropertyName("7_pick")] public int Pick7 { get; set; }
    [JsonPropertyName("7_win")] public int Win7 { get; set; }
    [JsonPropertyName("8_pick")] public int Pick8 { get; set; }
    [JsonPropertyName("8_win")] public int Win8 { get; set; }

    // bracket 1-8 is Herald to Immortal, 0 means all ranks combined
    public int GetPicks(int bracket)
    {
        switch (bracket)
        {
            case 1: return Pick1;
            case 2: return Pick2;
            case 3: return Pick3;
            case 4: return Pick4;
            case 5: return Pick5;
            case 6: return Pick6;
            case 7: return Pick7;
            case 8: return Pick8;
            default: return Pick1 + Pick2 + Pick3 + Pick4 + Pick5 + Pick6 + Pick7 + Pick8;
        }
    }

    public int GetWins(int bracket)
    {
        switch (bracket)
        {
            case 1: return Win1;
            case 2: return Win2;
            case 3: return Win3;
            case 4: return Win4;
            case 5: return Win5;
            case 6: return Win6;
            case 7: return Win7;
            case 8: return Win8;
            default: return Win1 + Win2 + Win3 + Win4 + Win5 + Win6 + Win7 + Win8;
        }
    }

    public double GetWinRate(int bracket)
    {
        int picks = GetPicks(bracket);
        if (picks == 0)
        {
            return 0;
        }
        return (double)GetWins(bracket) / picks * 100;
   }
       public string ImageUrl
    {
        get { return "https://cdn.cloudflare.steamstatic.com" + Img; }
    }   
    public string AttrName
    {
        get
        {
            if (PrimaryAttr == "str") return "Strength";
            if (PrimaryAttr == "agi") return "Agility";
            if (PrimaryAttr == "int") return "Intelligence";
            return "Universal";
        }
    }
}
