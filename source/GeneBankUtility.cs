using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RandomsGeneAssistant
{
    internal static class GeneBankUtility
    {
        public static List<Thing> GetPlayerGenebanks()
        {
            List<Thing> banks = new List<Thing>();
            if (Current.Game == null)
            {
                return banks;
            }

            foreach (Map map in Find.Maps)
            {
                if (map == null || !map.IsPlayerHome)
                {
                    continue;
                }

                banks.AddRange(map.listerThings.ThingsMatching(ThingRequest.ForGroup(ThingRequestGroup.GenepackHolder)));
            }

            return banks;
        }
    }
}
