using System.Collections.Generic;

namespace KoreanLogoThemes.Content;

internal static class FieldLogoTargets
{
    public static List<(string ModName, string TypeName, string FieldName, string AssetPath)> Get(
        KoreanLogoThemesConfig config)
    {
        var targets = new List<(string ModName, string TypeName, string FieldName, string AssetPath)>();

        // 칼라미티 오버홀
        if (config.ChangeLogoCalamityOverhaul)
        {
            targets.Add((
                "CalamityOverhaul",
                "CalamityOverhaul.Content.UIs.MainMenuOverUIs.AcknowledgmentUI",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/CalamityOverhaulLogoKor"
            ));
        }

        return targets;
    }
}
