using Verse;

namespace IndustrialAge.Objects;

public class PlaceWorker_OnTopOfWalls : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map,
        Thing thingToIgnore = null, Thing thing = null)
    {
        if (loc.GetThingList(map).Exists(IsWall))
        {
            return true;
        }

        return new AcceptanceReport("CCIA.PlaceOnTopOfWall".Translate());
    }

    private static bool IsWall(Thing thing)
    {
        return thing.def is { building.isPlaceOverableWall: true } or { IsSmoothed: true } ||
               thing.def.defName.Contains("Wall");
    }
}