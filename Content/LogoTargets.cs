using System.Collections.Generic;

namespace KoreanLogoThemes.Content;

internal static class LogoTargets
{
    public static List<(string ModName, string TypeName, string PropName, string AssetPath)> Get(
        KoreanLogoThemesConfig config)
    {
        var targets = new List<(string ModName, string TypeName, string PropName, string AssetPath)>();

        // 칼라미티
        if (config.ChangeLogoCalamity)
        {
            targets.Add((
                "CalamityMod",
                "CalamityMod.MainMenu.CalamityMainMenu",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/CalamityLogoKor"
            ));

            targets.Add((
                "CalamityMod",
                "CalamityMod.MainMenu.CalamityMainMenu_Classic",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/CalamityLogoKor"
            ));
        }

        // 칼라미티 모드 바닐라 음악 애드온
        if (config.ChangeLogoCalamityVanillaMusic)
        {
            targets.Add((
                "UnCalamityModMusic",
                "UnCalamityModMusic.Content.Menus.Menu1Resurrection",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/CalamityLogoResurrectionKor"
            ));

            targets.Add((
                "UnCalamityModMusic",
                "UnCalamityModMusic.Content.Menus.Menu2Memory",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/CalamityLogoMemoryKor"
            ));
        }

        // 칼라미티 애드온 - 인페르넘
        if (config.ChangeLogoInfernum)
        {
            targets.Add((
                "InfernumMode",
                "InfernumMode.Content.MainMenu.InfernumMainMenu",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/InfernumLogoKor"
            ));
        }

        // 칼라미티 애드온 - 카탈리스트
        if (config.ChangeLogoCatalyst)
        {
            targets.Add((
                "CatalystMod",
                "CatalystMod.Content.MainMenus.AstrageldonStyle",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/CatalystLogoKor"
            ));
        }

        // 파르고
        if (config.ChangeLogoFargo)
        {
            targets.Add((
                "FargowiltasSouls",
                "FargowiltasSouls.Content.UI.FargoMenuScreen",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/FargoLogoKor"
            ));

            targets.Add((
                "FargowiltasSouls",
                "FargowiltasSouls.Content.UI.FargoMenuScreen",
                "LogoGlow",
                "KoreanLogoThemes/Assets/Textures/FargoLogoGlowKor"
            ));
        }

        // 스타어보브
        if (config.ChangeLogoStarsAbove)
        {
            targets.Add((
                "StarsAbove",
                "StarsAbove.Menu.StarsAboveMainMenu",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/StarsAbove2LogoKor"
            ));

            targets.Add((
                "StarsAbove",
                "StarsAbove.Menu.StarsAboveMainMenu2",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/StarsAbove2LogoKor"
            ));
        }

        // 칼라미티 애드온 - 엔트로피
        if (config.ChangeLogoEntropy)
        {
            targets.Add((
                "CalamityEntropy",
                "CalamityEntropy.Content.Menu.EModMenu",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/EntropyLogoKor"
            ));

            targets.Add((
                "CalamityEntropy",
                "CalamityEntropy.Content.Menu.EModMenuAlt",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/EntropyLogoKor"
            ));
        }

        // 칼라미티 애드온 - 엔트로피 추가 음악
        if (config.ChangeLogoEntropyExtraMusic)
        {
            targets.Add((
                "EntropyExtraMusic",
                "EntropyExtraMusic.Content.EntropyExtraMusicMenu",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/EntropyExtraMusicLogoKor"
            ));
        }

        // 모드 오브 리뎀션
        if (config.ChangeLogoRedemption)
        {
            targets.Add((
                "Redemption",
                "Redemption.RedemptionMenu",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/RedemptionLogoKor"
            ));

            targets.Add((
                "Redemption",
                "Redemption.RedemptionMenu2",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/RedemptionLogoKor"
            ));
        }

        // 칼라미티 패이블스
        if (config.ChangeLogoFables)
        {
            targets.Add((
                "CalamityFables",
                "CalamityFables.Content.Menus.ElysiumMenu",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/FablesLogoKor"
            ));
        }
        
        // 프로스트번
        if (config.ChangeLogoFrostburn)
        {
            targets.Add((
                "Frostburn",
                "Frostburn.Content.Menus.ArouraSkyMenu",
                "Logo",
                "KoreanLogoThemes/Assets/Textures/FrostburnLogoKor"
            ));
        }
        return targets;
    }
}
