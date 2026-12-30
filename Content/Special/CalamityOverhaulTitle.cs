using System.Reflection;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria.ModLoader;

namespace KoreanLogoThemes.Content.Special;

internal static class CalamityOverhaulTitle
{
    public static ILHook TryHook(Mod mod, string typeName)
    {
        var type = mod.Code.GetType(typeName);

        if (type == null)
            return null;

        var method = type.GetMethod(
            "DrawTitle",
            BindingFlags.NonPublic | BindingFlags.Static);

        if (method == null)
            return null;

        return new ILHook(method, Hook);
    }

    private static void Hook(ILContext ctx)
    {
        var c = new ILCursor(ctx);

        if (!c.TryGotoNext(MoveType.After, i => i.MatchStloc(1)))
            return;

        c.Emit(OpCodes.Ldstr, "칼라미티 오버홀");
        c.Emit(OpCodes.Stloc, 1);
    }
}
