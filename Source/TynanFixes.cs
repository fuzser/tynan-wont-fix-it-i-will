using HarmonyLib;
using RimWorld;
using Verse;

namespace WorldLeader.TynanFixes;

[StaticConstructorOnStartup]
internal static class TynanFixes
{
    static TynanFixes()
    {
        new Harmony("worldleader.tynanfixes").PatchAll(typeof(TynanFixes).Assembly);
    }
}

[HarmonyPatch(typeof(IncidentWorker_Raid), nameof(IncidentWorker_Raid.ResolveRaidArriveMode))]
internal static class DarknessRaidArrivalPatch
{
    [HarmonyPrefix]
    private static bool PreserveDarknessArrival(IncidentParms parms)
    {
        // The quest sets this mode before calling a resolver that expects an unset mode.
        return parms.raidArrivalMode == null || parms.raidArrivalMode != PawnsArrivalModeDefOf.EdgeWalkInDarkness;
    }
}
