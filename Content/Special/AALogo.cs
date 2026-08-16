using MonoMod.Cil;

namespace KoreanLogoThemes.Content.Special;

internal static class AALogo
{
    private const string OriginalPath = "AAMod/Assets/Textures/Menu/StandardLogo/AALogo_";
    private const string ReplacementPath = "KoreanLogoThemes/Assets/Textures/AA/AALogoK_";

    public static void Hook(ILContext il)
    {
        ILCursor c = new(il);

        while (c.TryGotoNext(i => i.MatchLdstr(OriginalPath)))
        {
            c.Next.Operand = ReplacementPath;
        }
    }
}
