using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using ReLogic.Content;
using Terraria.ModLoader;

namespace KoreanLogoThemes.Content.Special;

internal static class FargoLogo
{
    private const string TypeName = "FargowiltasSouls.Content.UI.MainMenus.FargoMenuScreen";
    private const string MethodName = "PreDrawLogo";
    private const string MainLogoPath = "KoreanLogoThemes/Assets/Textures/Fargo/MenuLogo";
    private const string BottomLogoPath = "KoreanLogoThemes/Assets/Textures/Fargo/MenuLogo_Bottom";

    public static ILHook TryHook(Mod mod)
    {
        var type = mod.Code.GetType(TypeName);
        if (type == null)
        {
            mod.Logger.Warn($"Type {TypeName} not found in {mod.Name}.");
            return null;
        }

        var method = type.GetMethod(MethodName, BindingFlags.Public | BindingFlags.Instance);
        if (method == null)
        {
            mod.Logger.Warn($"Method {MethodName} not found in {TypeName}.");
            return null;
        }

        return new ILHook(method, HookPreDrawLogo);
    }

    private static void HookPreDrawLogo(ILContext il)
    {
        var c = new ILCursor(il);
        var drawMainLogo = typeof(FargoLogo).GetMethod(nameof(DrawMainLogo), BindingFlags.NonPublic | BindingFlags.Static);
        var drawBottomLogo = typeof(FargoLogo).GetMethod(nameof(DrawBottomLogo), BindingFlags.NonPublic | BindingFlags.Static);
        int drawIndex = 0;

        while (c.TryGotoNext(MoveType.Before, instruction => instruction.MatchCallvirt<SpriteBatch>("Draw")))
        {
            var replacement = drawIndex switch
            {
                0 => drawMainLogo,
                1 => drawBottomLogo,
                _ => null
            };

            if (replacement != null)
            {
                c.Next.OpCode = OpCodes.Call;
                c.Next.Operand = replacement;
                drawIndex++;
            }

            c.Index++;
        }

        if (drawIndex != 2)
            ModContent.GetInstance<KoreanLogoThemes>().Mod.Logger.Warn($"Expected two Fargo logo draw calls in {TypeName}.{MethodName}, found {drawIndex}.");
    }

    private static void DrawMainLogo(
        SpriteBatch spriteBatch,
        Texture2D texture,
        Vector2 position,
        Rectangle? sourceRectangle,
        Color color,
        float rotation,
        Vector2 origin,
        Vector2 scale,
        SpriteEffects effects,
        float layerDepth)
    {
        DrawReplacementLogo(
            spriteBatch, texture, position, sourceRectangle, color, rotation, origin, scale, effects, layerDepth,
            MainLogoPath);
    }

    private static void DrawBottomLogo(
        SpriteBatch spriteBatch,
        Texture2D texture,
        Vector2 position,
        Rectangle? sourceRectangle,
        Color color,
        float rotation,
        Vector2 origin,
        Vector2 scale,
        SpriteEffects effects,
        float layerDepth)
    {
        DrawReplacementLogo(
            spriteBatch, texture, position, sourceRectangle, color, rotation, origin, scale, effects, layerDepth,
            BottomLogoPath);
    }

    private static void DrawReplacementLogo(
        SpriteBatch spriteBatch,
        Texture2D originalTexture,
        Vector2 position,
        Rectangle? sourceRectangle,
        Color color,
        float rotation,
        Vector2 origin,
        Vector2 scale,
        SpriteEffects effects,
        float layerDepth,
        string assetPath)
    {
        var replacement = ModContent.Request<Texture2D>(assetPath, AssetRequestMode.ImmediateLoad).Value;
        var originalSize = sourceRectangle is Rectangle source
            ? new Vector2(source.Width, source.Height)
            : new Vector2(originalTexture.Width, originalTexture.Height);
        scale *= new Vector2(
            originalSize.X / replacement.Width,
            originalSize.Y / replacement.Height);
        origin *= new Vector2(
            replacement.Width / originalTexture.Width,
            replacement.Height / originalTexture.Height);

        spriteBatch.Draw(replacement, position, sourceRectangle, color, rotation, origin, scale, effects, layerDepth);
    }
}
