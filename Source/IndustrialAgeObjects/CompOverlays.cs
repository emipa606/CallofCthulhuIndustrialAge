using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace IndustrialAge.Objects;

public class GraphicOverlay
{
    public GraphicData graphicData;
    public Vector3 offset = Vector3.zero;
}

public class CompProperties_Overlays : CompProperties
{
    public List<GraphicOverlay> overlays = [];

    public CompProperties_Overlays()
    {
        compClass = typeof(CompOverlays);
    }
}

public class CompOverlays : ThingComp
{
    private CompProperties_Overlays Props => (CompProperties_Overlays)props;

    public override void PostDraw()
    {
        base.PostDraw();
        var drawPos = parent.DrawPos;
        drawPos.y += 0.046875f;

        foreach (var overlay in Props.overlays)
        {
            overlay.graphicData.Graphic.Draw(drawPos + overlay.offset, parent.Rotation, parent, 0f);
        }
    }
}
