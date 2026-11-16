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
}