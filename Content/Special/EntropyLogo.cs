using System;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria.ModLoader;

namespace KoreanLogoThemes.Content.Special;

internal static class EntropyLogo
{
    private const string GlowAsset = "KoreanLogoThemes/Assets/Textures/EntropyLogoGlowKor";
    
    public static ILHook TryHook(Mod mod)
    {
        var type = mod.Code.GetType("CalamityEntropy.Content.Menu.EModMenu");

        if (type == null)
        {
            mod.Logger.Warn("CalamityEntropy.Content.Menu.EModMenu not found.");
            return null;
        }

        var method = type.GetMethod("PreDrawLogo", BindingFlags.Public | BindingFlags.Instance);
        if (method == null)
        {
            mod.Logger.Warn("EModMenu.PreDrawLogo not found.");
            return null;
        }

        return new ILHook(method, ILHookPreDrawLogo);
    }

    public static ILHook TryHookAlt(Mod mod)
    {
        var type = mod.Code.GetType("CalamityEntropy.Content.Menu.EModMenuAlt");
        if (type == null)
        {
            mod.Logger.Warn("CalamityEntropy.Content.Menu.EModMenuAlt not found.");
            return null;
        }    
            

        var method = type.GetMethod("PreDrawLogo", BindingFlags.Public | BindingFlags.Instance);
        if (method == null)
        {
            mod.Logger.Warn("EModMenu.PreDrawLogo not found.");
            return null;
        }

        return new ILHook(method, ILHookPreDrawLogoAlt);
    }

    private static void ILHookPreDrawLogo(ILContext il)
    {
        var c = new ILCursor(il);

        if (!c.TryGotoNext(i => i.MatchLdstr("CalamityEntropy/Assets/Extra/Logool")))
        {
            return;
        }

        if (!c.TryGotoNext(i => i.MatchCallvirt<SpriteBatch>("Draw")))
        {
            return;
        }

        c.Remove();
        c.EmitDelegate<Action<SpriteBatch, Texture2D, Vector2, Rectangle?, Color, float, Vector2, float, SpriteEffects, float>>((sb, tex, pos, src, color, rot, origin, scale, effects, layer) =>
            sb.Draw(ModContent.Request<Texture2D>(GlowAsset, ReLogic.Content.AssetRequestMode.ImmediateLoad).Value, pos, src, color, rot, origin, scale, effects, layer));
    }

    private static void ILHookPreDrawLogoAlt(ILContext il)
    {
        var c = new ILCursor(il);

        int replaced = 0;

        while (c.TryGotoNext(i => i.MatchLdstr("CalamityEntropy/Assets/Extra/Logool")))
        {
            if (!c.TryGotoNext(i => i.MatchCallvirt<SpriteBatch>("Draw")))
                break;

            c.Remove();
            c.EmitDelegate<Action<SpriteBatch, Texture2D, Vector2, Rectangle?, Color, float, Vector2, float,
                SpriteEffects, float>>((sb, oldTex, pos, src, color, rot, origin, scale, effects, layer) =>
                sb.Draw(ModContent.Request<Texture2D>(GlowAsset, ReLogic.Content.AssetRequestMode.ImmediateLoad).Value,
                    pos, src, color, rot, origin, scale, effects, layer));

            replaced++;
        }
    }
}
