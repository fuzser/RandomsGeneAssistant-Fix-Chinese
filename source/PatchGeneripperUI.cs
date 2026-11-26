using System;
using System.Collections.Generic;
using Verse;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using System.Reflection;

namespace RandomsGeneAssistant
{
    public static class PatchGeneripperUI
    {
        public static void HandlePatch(Harmony har)
        {
            bool geneRipperLoaded = LoadedModManager.RunningModsListForReading.Any(m =>
                string.Equals(m.PackageId, "danielwedemeyer.generipper", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(m.PackageId, "Defi.GeneRipper", StringComparison.OrdinalIgnoreCase));

            if (!geneRipperLoaded)
            {
                return;
            }

            MethodBase targetMethod = TargetMethod();
            if (targetMethod == null)
            {
                Log.Warning("[Random's Gene Assistant] Gene Ripper is loaded, but its gene drawing method could not be found. The compatibility patch was skipped.");
                return;
            }

            har.Patch(targetMethod, new HarmonyMethod(typeof(PatchGeneripperUI).GetMethod(nameof(Prefix), BindingFlags.Static | BindingFlags.Public)));
        }

        public static MethodBase TargetMethod()
        {
            Type dialogType = AccessTools.TypeByName("GeneRipper.Dialog_SelectGene") ?? AccessTools.TypeByName("Dialog_SelectGene");
            if (dialogType == null)
            {
                return null;
            }

            return AccessTools.FirstMethod(dialogType, method =>
            {
                if (method.Name != "DrawGeneBasics")
                {
                    return false;
                }

                ParameterInfo[] parameters = method.GetParameters();
                return parameters.Length == 5 && parameters[0].ParameterType == typeof(GeneDef);
            });
        }


        [HarmonyPrefix]
        public static void Prefix(GeneDef gene, Rect geneRect, GeneType geneType, ref bool doBackground, bool overridden)
        {
            //  Get genebanks from every loaded player colony so Gene Ripper
            //  also works when it is used on a quest or encounter map.
            List<Thing> banks = GeneBankUtility.GetPlayerGenebanks();
            if ((banks == null) || (banks.Count == 0)) { return; }

            //  Init tracking vars
            int findQuality = 0;
            if (SettingsRef.ignoredGenes.Contains(gene))
            {
                findQuality = -1;
            }
            else
            {
                //  Loop through buildings
                foreach (Thing b in banks)
                {
                    //  Get the genepacks
                    CompGenepackContainer comp = b.TryGetComp<CompGenepackContainer>();
                    foreach (Genepack gp in comp.ContainedGenepacks)
                    {
                        //  Scan each gene
                        foreach (GeneDef g in gp.GeneSet.GenesListForReading)
                        {
                            if (g == gene)
                            {
                                findQuality = gp.GeneSet.GenesListForReading.Count == 1 ? 2 : 1;
                            }

                            if (findQuality > 0)
                            {
                                break;
                            }
                        }
                        if (findQuality == 2)
                        {
                            break;
                        }
                    }
                    if (findQuality == 2)
                    {
                        break;
                    }
                }
            }

            //  Draw our own background
            GUI.BeginGroup(geneRect);
            Rect rect1 = geneRect.AtZero();

            Color c = SettingsRef.red;
            if (findQuality == 1)
            {
                c = SettingsRef.yellow;
            }
            else if (findQuality == 2)
            {
                c = SettingsRef.green;
            }
            else if (findQuality == -1)
            {
                c = SettingsRef.gray;
            }
            Widgets.DrawBoxSolid(rect1, c);
            GUI.color = new Color(1f, 1f, 1f, 0.05f);
            Widgets.DrawBox(rect1);
            GUI.color = Color.white;
            
            GUI.EndGroup();

            //  Override the previous background
            doBackground = false;
        }
    }
}
