using System;
using System.Collections.Generic;
using Verse;
using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace RandomsGeneAssistant
{
    [HarmonyPatch]
    public static class PatchGeneAssemblerFilledSlots
    {
        //  Taken from the Gene Assembler
        [HarmonyPatch(typeof(Building_GeneAssembler), nameof(Building_GeneAssembler.GetInspectString))]
        [HarmonyPostfix]
        public static void GetInspectString_Postfix(Building_GeneAssembler __instance, ref string __result)
        {
            int filled = 0;
            int total = 0;

            //  
            List<Thing> connectedFacilities = __instance.ConnectedFacilities;
            if (connectedFacilities != null)
            {
                foreach (Thing thing in connectedFacilities)
                {
                    CompGenepackContainer comp = thing.TryGetComp<CompGenepackContainer>();
                    if (comp != null)
                    {
                        filled += comp.ContainedGenepacks.Count;
                        total += comp.Props.maxCapacity;
                    }
                }
            }

            string filledSlots = "RGA_FilledSlots".Translate(filled, total);

            // RimWorld 1.7 rejects inspect strings containing empty lines. The
            // vanilla assembler can return an empty string, so do not prepend a
            // separator unless there is already inspect text to separate from.
            string existingInspectString = (__result ?? string.Empty).TrimEnd('\r', '\n');
            __result = existingInspectString.Length == 0
                ? filledSlots
                : existingInspectString + "\n" + filledSlots;
        }
    }
}
