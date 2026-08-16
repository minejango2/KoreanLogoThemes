using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace KoreanLogoThemes;

public class KoreanLogoThemesConfig : ModConfig
{
    public static KoreanLogoThemesConfig Instance => ModContent.GetInstance<KoreanLogoThemesConfig>();

    public override ConfigScope Mode => ConfigScope.ClientSide;

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoCalamity { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoCalamityVanillaMusic { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoInfernum { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoCatalyst { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoFargo { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoStarsAbove { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoCalamityOverhaul { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoEntropy { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoEntropyExtraMusic { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoRedemption { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoFables { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoAA { get; set; }

    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoSpiritReforged { get; set; }
    
    [DefaultValue(true)]
    [ReloadRequired]
    public bool ChangeLogoFrostburn { get; set; }
}
