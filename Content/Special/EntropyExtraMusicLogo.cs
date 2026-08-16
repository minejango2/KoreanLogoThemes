using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria.ModLoader;

namespace KoreanLogoThemes.Content.Special;

internal static class EntropyExtraMusicLogo
{
    private const string TypeName = "EntropyExtraMusic.Content.EntropyExtraMusicMenu";
    private const string MethodName = "PreDrawLogo";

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

        return new ILHook(method, ILHookPreDrawLogo);
    }

    private static void ILHookPreDrawLogo(ILContext il)
    {
        var c = new ILCursor(il);

        int replaced = 0;

        while (c.TryGotoNext(i => i.MatchLdstr("EntropyExtramusic/Assets/Menu/LogoOutline")))
        {
            c.Next.Operand = "KoreanLogoThemes/Assets/Textures/EntropyExtraMusicLogoGlowKor";
            replaced++;
        }
    }
}
