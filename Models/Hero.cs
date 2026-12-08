using System.Text.Json.Serialization;

namespace Dota2HeroStatsBrowser.Models;

public class Hero
{
    public static readonly string[] RankNames = { "Herald", "Guardian", "Crusader", "Archon", "Legend", "Ancient", "Divine", "Immortal" };
    
    private const int HealthPerStr = 24;
    private const int ManaPerInt = 12;
    private const double ArmorPerAgi = 1.0 / 6;
    private const double UniversalDamageMultiplier = 0.7;
    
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
    [JsonPropertyName("base_str")] public int BaseStr { get; set; }
    [JsonPropertyName("base_agi")] public int BaseAgi { get; set; }
    [JsonPropertyName("base_int")] public int BaseInt { get; set; }
    [JsonPropertyName("str_gain")] public double StrGain { get; set; }
    [JsonPropertyName("agi_gain")] public double AgiGain { get; set; }
    [JsonPropertyName("int_gain")] public double IntGain { get; set; }
    [JsonPropertyName("base_health_regen")] public double BaseHealthRegen { get; set; }
    [JsonPropertyName("base_mana_regen")] public double BaseManaRegen { get; set; }
    [JsonPropertyName("base_mr")] public int BaseMr { get; set; }
    [JsonPropertyName("base_attack_time")] public double BaseAttackTime { get; set; }
    [JsonPropertyName("projectile_speed")] public int ProjectileSpeed { get; set; }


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
    public double PrimaryAttrValue
    {
        get
        {
            if (PrimaryAttr == "str") return BaseStr;
            if (PrimaryAttr == "agi") return BaseAgi;
            if (PrimaryAttr == "int") return BaseInt;
            return (BaseStr + BaseAgi + BaseInt) * UniversalDamageMultiplier;
        }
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
    public double Level1Health
    {
        get { return BaseHealth + BaseStr * HealthPerStr; }
    }
    public double Level1Mana
    {
        get { return BaseMana + BaseInt * ManaPerInt; }
    }
    public double Level1Armor
    {
        get { return BaseArmor + BaseAgi * ArmorPerAgi; }
    }
    public double Level1DamageMin
    {
        get { return AttackMin + PrimaryAttrValue; }
    }
    public double Level1DamageMax
    {
        get { return AttackMax + PrimaryAttrValue; }
    }
}