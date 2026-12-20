using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace IndustrialAge.Objects;

[StaticConstructorOnStartup]
public static class BuildingExtensionHarmonyPatches
{
    static BuildingExtensionHarmonyPatches()
    {
        var harmony = new Harmony("IndustrialAgeObjects.BuildingExtension");
        harmony.Patch(
            AccessTools.Method(typeof(GenSpawn), nameof(GenSpawn.SpawningWipes)),
            postfix: new HarmonyMethod(typeof(BuildingExtensionHarmonyPatches), nameof(SpawningWipesPostfix)));
        harmony.Patch(
            AccessTools.Method(typeof(GenConstruct), nameof(GenConstruct.CanPlaceBlueprintOver)),
            postfix: new HarmonyMethod(typeof(BuildingExtensionHarmonyPatches), nameof(CanPlaceBlueprintOverPostfix)));
    }

    public static void SpawningWipesPostfix(BuildableDef newEntDef, BuildableDef oldEntDef, ref bool __result)
    {
        if (!__result && newEntDef is ThingDef newDef && oldEntDef is ThingDef oldDef &&
            HasSharedWipeCategory(newDef, oldDef))
        {
            __result = true;
        }
    }

    public static void CanPlaceBlueprintOverPostfix(BuildableDef newDef, ThingDef oldDef, ref bool __result)
    {
        if (__result && newDef is ThingDef thingDef && HasSharedWipeCategory(thingDef, oldDef))
        {
            __result = false;
        }
    }

    private static bool HasSharedWipeCategory(ThingDef newDef, ThingDef oldDef)
    {
        var newCategories = GetWipeCategories(newDef);
        var oldCategories = GetWipeCategories(oldDef);
        return newCategories != null && oldCategories != null && newCategories.Overlaps(oldCategories);
    }

    private static HashSet<string> GetWipeCategories(ThingDef thingDef)
    {
        return GenConstruct.BuiltDefOf(thingDef)?.GetModExtension<BuildingExtension>()?.WipeCategories;
    }
}