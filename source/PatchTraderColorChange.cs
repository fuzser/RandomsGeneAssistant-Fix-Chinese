using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistant
{
    [HarmonyPatch]
    public static class PatchTraderColorChange
    {
        [HarmonyPatch(typeof(TradeUI), nameof(TradeUI.DrawTradeableRow))]
        [HarmonyPrefix]
        public static void DrawTradeableRow_Prefix(Rect rect, Tradeable trad, int index)
        {
            if (trad.ThingDef != ThingDefOf.Genepack) { return; }

            Genepack genepack = trad.AnyThing as Genepack;
            if (genepack == null) { return; }

            // Colony things are preferred by Tradeable.AnyThing. Exclude that
            // exact pack so the color describes what remains after selling it.
            Genepack excluded = trad.FirstThingColony as Genepack;
            if (!TradeGeneStatusUtility.TryGetQuality(genepack, excluded, out int quality)) { return; }

            Color color = SettingsRef.red;
            if (quality == 1)
            {
                color = SettingsRef.yellow;
            }
            else if (quality == 2)
            {
                color = SettingsRef.green;
            }

            Widgets.DrawBoxSolid(rect, color);
            GUI.color = Color.white;
        }
    }
}
