using UnityEngine;
using Verse;

namespace IndustrialAge.Objects;

[StaticConstructorOnStartup]
internal static class TexButton
{
    public static readonly Texture2D Drop = ContentFinder<Texture2D>.Get("UI/Buttons/Drop");
}