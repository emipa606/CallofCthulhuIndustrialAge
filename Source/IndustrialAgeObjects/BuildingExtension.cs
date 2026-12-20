using System;
using System.Collections.Generic;
using Verse;

namespace IndustrialAge.Objects;

public class BuildingExtension : DefModExtension
{
    private List<string> wipeCategories;

    [field: Unsaved]
    public HashSet<string> WipeCategories
    {
        get
        {
            if (field == null && wipeCategories != null)
            {
                field = [with(StringComparer.OrdinalIgnoreCase), .. wipeCategories];
            }

            return field;
        }
    }
}