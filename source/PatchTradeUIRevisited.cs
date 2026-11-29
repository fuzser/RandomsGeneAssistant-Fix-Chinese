using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace RandomsGeneAssistant
{
    public static class PatchTradeUIRevisited
    {
        public static void HandlePatch(Harmony har)
        {
            if (LoadedModManager.RunningModsListForReading.Any(m => m.PackageId == "hobtook.tradeui"))
            {
                har.Patch(TargetMethod(), new HarmonyMethod(typeof(PatchTradeUIRevisited).GetMethod(nameof(Prefix), BindingFlags.Static | BindingFlags.Public)));
            }
        }

        public static MethodBase TargetMethod()
        {
            return AccessTools.FirstMethod(AccessTools.TypeByName("Harmony_DialogTrade_FillMainRect"), method => method.Name == "MyDrawTradableRow");
        }

        [HarmonyPrefix]
        public static void Prefix(Rect mainRect, Tradeable trad, int index, bool isOurs)
        {
            if (trad.ThingDef != ThingDefOf.Genepack) { return; }

            Genepack genepack = (isOurs ? trad.FirstThingColony : trad.FirstThingTrader) as Genepack
                ?? trad.AnyThing as Genepack;
            if (genepack == null) { return; }

            Genepack excluded = isOurs ? genepack : null;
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

            Widgets.DrawBoxSolid(mainRect, color);
            GUI.color = Color.white;
        }
    }
}
