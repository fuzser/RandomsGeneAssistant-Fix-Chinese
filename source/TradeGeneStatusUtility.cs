using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace RandomsGeneAssistant
{
    internal static class TradeGeneStatusUtility
    {
        public static bool TryGetQuality(Genepack target, Genepack excluded, out int quality)
        {
            quality = 0;
            if (target?.GeneSet?.GenesListForReading == null || target.GeneSet.GenesListForReading.Count == 0)
            {
                return false;
            }

            List<Thing> banks = GeneBankUtility.GetPlayerGenebanks();
            if (banks.Count == 0)
            {
                return false;
            }

            Dictionary<GeneDef, int> geneQuality = new Dictionary<GeneDef, int>();
            foreach (GeneDef gene in target.GeneSet.GenesListForReading)
            {
                geneQuality[gene] = SettingsRef.ignoredGenes.Contains(gene) ? 2 : 0;
            }

            foreach (Thing bank in banks)
            {
                CompGenepackContainer container = bank.TryGetComp<CompGenepackContainer>();
                if (container == null)
                {
                    continue;
                }

                foreach (Genepack storedPack in container.ContainedGenepacks)
                {
                    // A colony-owned trade item must not count as proof that its
                    // own genes remain available after it is sold.
                    if (storedPack == null || ReferenceEquals(storedPack, excluded))
                    {
                        continue;
                    }

                    List<GeneDef> storedGenes = storedPack.GeneSet.GenesListForReading;
                    bool isSubsetOfTarget = storedGenes.TrueForAll(geneQuality.ContainsKey);

                    foreach (GeneDef storedGene in storedGenes)
                    {
                        if (!geneQuality.TryGetValue(storedGene, out int currentQuality))
                        {
                            continue;
                        }

                        geneQuality[storedGene] = isSubsetOfTarget ? 2 : System.Math.Max(currentQuality, 1);
                    }

                    if (geneQuality.Values.All(value => value == 2))
                    {
                        quality = 2;
                        return true;
                    }
                }
            }

            // Composite trade packs are yellow as soon as at least one target
            // gene is owned. Red is reserved for no overlap at all.
            quality = geneQuality.Values.Any(value => value > 0) ? 1 : 0;
            return true;
        }
    }
}
