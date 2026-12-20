using RimWorld;
using Verse;
using Verse.AI;

namespace IndustrialAge.Objects;

public class JoyGiver_ListenToBuilding : JoyGiver_InteractBuilding
{
    public override bool CanInteractWith(Pawn pawn, Thing t, bool inBed)
    {
        if (!base.CanInteractWith(pawn, t, inBed))
        {
            return false;
        }

        if (!inBed)
        {
            return true;
        }

        var layingDownBed = pawn.CurrentBed();

        return ListenBuildingUtility.CanListenFromBed(pawn, layingDownBed, t);
    }

    public override Job TryGivePlayJob(Pawn pawn, Thing bestGame)
    {
        if (!ListenBuildingUtility.TryFindBestListenCell(bestGame, pawn, def.desireSit, out var vec, out var t2) &&
            !ListenBuildingUtility.TryFindBestListenCell(bestGame, pawn, false, out vec, out t2))
        {
            return null;
        }

        if (t2 == null)
        {
            return new Job(def.jobDef, bestGame, vec, (Building)null);
        }

        if (vec != t2.Position)
        {
            return new Job(def.jobDef, bestGame, vec, t2);
        }

        return !pawn.Map.reservationManager.CanReserve(pawn, t2) ? null : new Job(def.jobDef, bestGame, vec, t2);
    }
}