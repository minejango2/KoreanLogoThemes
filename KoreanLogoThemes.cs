using System;
using System.Collections.Generic;
using System.Reflection;
using ReLogic.Content;
using Terraria.ModLoader;
using MonoMod.RuntimeDetour;
using KoreanLogoThemes.Content;
using KoreanLogoThemes.Content.Special;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil.Cil;
using MonoMod.Cil;

namespace KoreanLogoThemes;

public class KoreanLogoThemes : ModSystem
{
    private static readonly Dictionary<(string typeName, string propName), ILHook> logoILHookList = new();

    private Asset<Texture2D> originalLogo;

    public override void Load()
    {
        Mod.Logger.Info("Load() KoreanLogoThemes");
        var config = ModContent.GetInstance<KoreanLogoThemesConfig>();
        // 에인션츠 어웨이큰드
        if (config.ChangeLogoAA)
        {
            if (ModLoader.TryGetMod("AAMod", out var aamod))
            {
                Type menuType = aamod.Code.GetType("AAMod.Content.Menus.AAModMenuBase");
                if (menuType == null)
                    return;

                MethodInfo method = menuType.GetMethod("PreDrawLogo", BindingFlags.Instance | BindingFlags.Public);
                if (method == null)
                    return;

                var hook = new ILHook(method, AALogo.Hook);
                logoILHookList[("AAMod.Content.Menus.AAModMenuBase", "PreDrawLogo")] = hook;
            }
        }
    }

    public override void PostSetupContent()
    {
        // tModLoader default logo
        var field = typeof(ModMenu).GetField("modLoaderLogo", BindingFlags.NonPublic | BindingFlags.Static);
        if (field != null)
        {
            originalLogo = (Asset<Texture2D>)field.GetValue(null);
            field.SetValue(null, ModContent.Request<Texture2D>("KoreanLogoThemes/Assets/Textures/tModLoaderLogoKor", AssetRequestMode.ImmediateLoad));
        }

        var config = ModContent.GetInstance<KoreanLogoThemesConfig>();

        // LogoTargets
        foreach (var (modName, typeName, propName, assetPath) in LogoTargets.Get(config))
        {
            if (ModLoader.TryGetMod(modName, out var mod))
            {
                ILHookPropLogo(mod, typeName, propName, assetPath);
            }
            else
            {
                Mod.Logger.Info($"Mod {modName} not found, skipping {typeName}.{propName}.");
            }
        }

        // FieldLogoTargets
        foreach (var (modName, typeName, fieldName, assetPath) in FieldLogoTargets.Get(config))
        {
            if (ModLoader.TryGetMod(modName, out var mod))
            {
                HookFieldLogo(mod, typeName, fieldName, assetPath);
            }
            else
            {
                Mod.Logger.Info($"Mod {modName} not found, skipping {typeName}.{fieldName}.");
            }
        }

        // 칼라미티 애드온 - 엔트로피
        if (config.ChangeLogoEntropy)
        {
            if (ModLoader.TryGetMod("CalamityEntropy", out var entropy))
            {
                var hook = EntropyLogo.TryHook(entropy);
                if (hook != null)
                    logoILHookList[("CalamityEntropy.Content.Menu.EModMenu", "PreDrawLogo")] = hook;

                var altHook = EntropyLogo.TryHookAlt(entropy);
                if (altHook != null)
                    logoILHookList[("CalamityEntropy.Content.Menu.EModMenuAlt", "PreDrawLogo")] = altHook;
            }
        }

        // 칼라미티 애드온 - 엔트로피 추가 음악
        if (config.ChangeLogoEntropyExtraMusic)
        {
            if (ModLoader.TryGetMod("EntropyExtraMusic", out var entropyMusic))
            {
                var hook = EntropyExtraMusicLogo.TryHook(entropyMusic);

                if (hook != null)
                    logoILHookList[("EntropyExtraMusic.Content.EntropyExtraMusicMenu", "PreDrawLogo")] = hook;
            }
        }

        // 파르고
        if (config.ChangeLogoFargo && ModLoader.TryGetMod("FargowiltasSouls", out var fargo))
        {
            var hook = FargoLogo.TryHook(fargo);
            if (hook != null)
                logoILHookList[("FargowiltasSouls.Content.UI.MainMenus.FargoMenuScreen", "PreDrawLogo")] = hook;
        }
        
        // 스피릿 리포지드
        if (config.ChangeLogoSpiritReforged)
        {
            if (ModLoader.TryGetMod("SpiritReforged", out var spiritReforged))
            {
                var hook = SpiritReforgedLogo.TryHook(spiritReforged);
                if (hook != null)
                {
                    logoILHookList[("SpiritReforged.Common.Visuals.SpiritLogo", "LoadAssets")] = hook;
                }
            }
        }
        
        // 칼라미티 오버홀
        if (config.ChangeLogoCalamityOverhaul)
        {
            if (ModLoader.TryGetMod("CalamityOverhaul", out var calamityOverhaul))
            {
                var shenyoHook = CalamityOverhaulTitle.TryHook(calamityOverhaul,
                    "CalamityOverhaul.Content.MainMenus.Shenyo.ShenyoMenuButtons");

                if (shenyoHook != null)
                {
                    logoILHookList[("CalamityOverhaul.Content.MainMenus.Shenyo.ShenyoMenuButtons", "DrawTitle")] =
                        shenyoHook;
                }

                var himayoHook = CalamityOverhaulTitle.TryHook(calamityOverhaul,
                    "CalamityOverhaul.Content.MainMenus.Himayo.HimayoMenuButtons");

                if (himayoHook != null)
                {
                    logoILHookList[("CalamityOverhaul.Content.MainMenus.Himayo.HimayoMenuButtons", "DrawTitle")] =
                        himayoHook;
                }
            }
        }
    }

    private void ILHookPropLogo(Mod mod, string typeName, string propName, string assetPath)
    {
        var type = mod.Code.GetType(typeName);
        if (type == null)
        {
            Mod.Logger.Warn($"Type {typeName} not found in {mod.Name}.");
            return;
        }

        var prop = type.GetProperty(propName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        if (prop == null)
        {
            Mod.Logger.Warn($"Property {propName} not found in {typeName}.");
            return;
        }

        var target = prop.GetGetMethod(nonPublic: true);
        if (target == null)
        {
            Mod.Logger.Warn($"Getter for {propName} not found in {typeName}.");
            return;
        }

        var logoILHook = new ILHook(target, ctx =>
        {
            var c = new ILCursor(ctx);
            c.EmitDelegate<Func<Asset<Texture2D>>>(() =>
            {
                return ModContent.Request<Texture2D>(assetPath, AssetRequestMode.ImmediateLoad);
            });
            c.Emit(OpCodes.Ret);
        });

        logoILHookList[(typeName, propName)] = logoILHook;
    }

    private void HookFieldLogo(Mod mod, string typeName, string fieldName, string assetPath)
    {
        var type = mod.Code.GetType(typeName);
        if (type == null)
        {
            Mod.Logger.Warn($"Type {typeName} not found in {mod.Name}.");
            return;
        }

        var field = type.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
        if (field == null)
        {
            Mod.Logger.Warn($"Field {fieldName} not found in {typeName}.");
            return;
        }

        var asset = ModContent.Request<Texture2D>(assetPath, AssetRequestMode.ImmediateLoad);
        field.SetValue(null, asset);
        Mod.Logger.Info($"{mod.Name} Logo replaced.");
    }

    public override void Unload()
    {
        Mod.Logger.Info($"Unload() KoreanLogoThemes - hooks: {logoILHookList.Count}");
        
        foreach (var logoILHook in logoILHookList.Values)
            logoILHook.Dispose();
        
        logoILHookList.Clear();

        var field = typeof(ModMenu).GetField("modLoaderLogo", BindingFlags.NonPublic | BindingFlags.Static);
        if (field != null && originalLogo != null)
        {
            field.SetValue(null, originalLogo);
        }

        originalLogo = null;
    }
}
