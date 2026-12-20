using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace IndustrialAge.Objects;

public class JobDriver_AutoPlayListenGramophone : JobDriver
{
    private readonly TargetIndex BedIndex = TargetIndex.C;
    private readonly TargetIndex ChairIndex = TargetIndex.B;

    private readonly TargetIndex GramophoneIndex = TargetIndex.A;

    private string report = "";

    private Building_Gramophone Gramophone =>
        pawn.jobs.curJob.GetTarget(GramophoneIndex).Thing as Building_Gramophone ??
        throw new InvalidOperationException("Gramophone is missing.");

    private int Duration { get; } = 400;

    public override bool TryMakePreToilReservations(bool errorOnFailed)
    {
        return true;
    }

    public override string GetReport()
    {
        return report != "" ? base.ReportStringProcessed(report) : base.GetReport();
    }

    //What should we do?
    public override IEnumerable<Toil> MakeNewToils()
    {
        //Check it out. Can we go there?
        this.FailOnDespawnedNullOrForbidden(GramophoneIndex);

        //Wait a minute, is this thing already playing?
        if (!Gramophone.IsOn())
        {
            if (job.targetA.Thing is Building_Radio)
            {
                report = "CCIA.Playing".Translate();
            }

            // Toil 1:
            // Reserve Target (TargetPack A is selected (It has the info where the target cell is))
            yield return Toils_Reserve.Reserve(GramophoneIndex);

            // Toil 2:
            // Go to the thing.
            yield return Toils_Goto.GotoThing(GramophoneIndex, PathEndMode.Touch);

            // Toil 3:
            // Wind up the gramophone
            var wind = new Toil
            {
                defaultCompleteMode = ToilCompleteMode.Delay,
                defaultDuration = Duration
            };
            wind.WithProgressBarToilDelay(GramophoneIndex);
            wind.PlaySustainerOrSound(job.targetA.Thing is Building_Radio
                ? DefDatabase<SoundDef>.GetNamed("Estate_RadioSeeking")
                : DefDatabase<SoundDef>.GetNamed("Estate_GramophoneWindup"));

            wind.initAction = delegate { Gramophone.StopMusic(); };
            yield return wind;

            // Toil 4:
            // Play music.

            var toilPlayMusic = new Toil
            {
                defaultCompleteMode = ToilCompleteMode.Instant,
                initAction = delegate { Gramophone.PlayMusic(pawn); }
            };
            yield return toilPlayMusic;
        }

        Toil toil;
        if (TargetC is { HasThing: true, Thing: Building_Bed bed }) //If we have a bed, lie in bed to listen.
        {
            this.KeepLyingDown(BedIndex);
            yield return Toils_Reserve.Reserve(BedIndex, bed.SleepingSlotsCount);
            yield return Toils_Bed.ClaimBedIfNonMedical(BedIndex);
            yield return Toils_Bed.GotoBed(BedIndex);
            toil = Toils_LayDown.LayDown(BedIndex, true, false);
            toil.AddFailCondition(() => !pawn.Awake());
        }
        else
        {
            if (TargetC.HasThing)
            {
                yield return Toils_Reserve.Reserve(BedIndex);
            }

            yield return Toils_Goto.GotoCell(ChairIndex, PathEndMode.OnCell);
            toil = new Toil();
        }

        toil.AddPreTickIntervalAction(delegate(int delta)
        {
            ListenTickAction(delta);
            if (job.targetA.Thing is Building_Radio)
            {
                report = "CCIA.Listening".Translate();
            }
        });
        toil.AddFinishAction(delegate { JoyUtility.TryGainRecRoomThought(pawn); });
        toil.defaultCompleteMode = ToilCompleteMode.Delay;
        toil.defaultDuration = job.def.joyDuration;
        yield return toil;
    }

    protected virtual void ListenTickAction(int delta)
    {
        if (!Gramophone.IsOn())
        {
            EndJobWith(JobCondition.Incompletable);
            return;
        }

        pawn.rotationTracker.FaceCell(TargetA.Cell);
        pawn.GainComfortFromCellIfPossible(delta);
        var statValue = TargetThingA.GetStatValue(StatDefOf.JoyGainFactor);
        JoyUtility.JoyTickCheckEnd(pawn, delta, JoyTickFullJoyAction.EndJob, statValue);
    }
}

/*

This is the needed XML file to make a real Job from the JobDriver

<?xml version="1.0" encoding="utf-8" ?>
<JobDefs>
<!--========= Job ============-->
    <JobDef>
    <defName>PlayGramophone</defName>
    <driverClass>ArkhamEstate.JobDriver_PlayGramophone</driverClass>
    <reportString>Winding up gramophone.</reportString>
    </JobDef>
</JobDefs>

*/