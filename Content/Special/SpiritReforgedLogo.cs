using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using ReLogic.Content;
using Terraria.ModLoader;

namespace KoreanLogoThemes.Content.Special;

internal static class SpiritReforgedLogo
{
    private const string TypeName = "SpiritReforged.Common.Visuals.SpiritLogo";
    private const string MethodName = "LoadAssets";

    private static readonly Dictionary<string, string> TextureReplacements = new()
    {
        ["sTexture"] = "KoreanLogoThemes/Assets/Textures/Spirit/LogoSK",
        ["sOutlineTexture"] = "KoreanLogoThemes/Assets/Textures/Spirit/LogoSOutlineK",
        ["piritTexture"] = "KoreanLogoThemes/Assets/Textures/Spirit/LogoPiritK",
        ["piritOutlineTexture"] = "KoreanLogoThemes/Assets/Textures/Spirit/LogoPiritOutlineK",
        ["reforgedTexture"] = "KoreanLogoThemes/Assets/Textures/Spirit/LogoReforgedK",
        ["pirtTexture"] = "KoreanLogoThemes/Assets/Textures/Spirit/LogoPirtK",
        ["pirtOutlineTexture"] = "KoreanLogoThemes/Assets/Textures/Spirit/LogoPirtOutlineK"
    };

    public static ILHook TryHook(Mod mod)
    {
        var type = mod.Code.GetType(TypeName);
        if (type == null)
        {
            mod.Logger.Warn($"Type {TypeName} not found in {mod.Name}.");
            return null;
        }

        var method = type.GetMethod(MethodName, BindingFlags.NonPublic | BindingFlags.Static);
        if (method == null)
        {
            mod.Logger.Warn($"Method {MethodName} not found in {TypeName}.");
            return null;
        }

        return new ILHook(method, ILHookLoadAssets);
    }

    private static void ILHookLoadAssets(ILContext il)
    {
        var c = new ILCursor(il);
        if (!c.TryGotoNext(MoveType.Before, i => i.MatchRet())) return;

        c.EmitDelegate(ReplaceTextures);
    }

    private static void ReplaceTextures()
    {
        var mod = ModContent.GetInstance<KoreanLogoThemes>();
        if (!ModLoader.TryGetMod("SpiritReforged", out var spiritReforged))
            return;

        var type = spiritReforged.Code.GetType(TypeName);
        if (type == null)
            return;

        foreach (var (fieldName, assetPath) in TextureReplacements)
        {
            var field = type.GetField(
                fieldName,
                BindingFlags.NonPublic | BindingFlags.Static
            );

            if (field == null) continue;

            var asset = ModContent.Request<Texture2D>(assetPath, AssetRequestMode.ImmediateLoad);

            field.SetValue(null, asset);
        }
    }
}
