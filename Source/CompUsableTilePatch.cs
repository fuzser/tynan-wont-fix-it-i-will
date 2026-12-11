using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace WorldLeader.TynanFixes;

[HarmonyPatch(typeof(CompUsable), nameof(CompUsable.CanBeUsedBy), typeof(Pawn), typeof(bool), typeof(bool))]
internal static class CompUsableTilePatch
{
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> UseHeldTile(IEnumerable<CodeInstruction> instructions)
    {
        var body = instructions.ToList();
        MethodInfo mapHeld = AccessTools.PropertyGetter(typeof(Thing), nameof(Thing.MapHeld));
        MethodInfo mapTile = AccessTools.PropertyGetter(typeof(Map), nameof(Map.Tile));
        int site = -1;
        for (int i = 1; i < body.Count - 1; i++)
        {
            if (body[i - 1].opcode != OpCodes.Ldarg_1 || !body[i].Calls(mapHeld) || !body[i + 1].Calls(mapTile))
            {
                continue;
            }
            if (site >= 0 || body[i + 1].labels.Count != 0 || body[i + 1].blocks.Count != 0)
            {
                site = -1;
                break;
            }
            site = i;
        }

        if (site < 0)
        {
            Log.WarningOnce("[泰南不修我来修] The expected CanBeUsedBy tile lookup was not found. Patch skipped.", 149826554);
            return body;
        }

        // Replace only the lookup. Keep the original eligibility checks, effects,
        // drug policy and item consumption logic in charge.
        body[site].opcode = OpCodes.Call;
        body[site].operand = AccessTools.Method(typeof(CompUsableTilePatch), nameof(ResolveTile));
        body[site + 1].opcode = OpCodes.Nop;
        body[site + 1].operand = null;
        return body;
    }

    private static PlanetTile ResolveTile(Pawn pawn) => pawn.MapHeld?.Tile ?? pawn.Tile;
}
