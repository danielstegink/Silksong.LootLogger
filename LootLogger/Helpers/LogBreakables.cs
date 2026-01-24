using System;
using System.Collections.Generic;
using System.Linq;
using TeamCherry.SharedUtils;
using UnityEngine;
using static RosaryCacheString;

namespace LootLogger.Helpers
{
    public static class LogBreakables
    {
        /// <summary>
        /// Logs each breakable object that drops loot
        /// </summary>
        public static void Log()
        {
            Breakables();
            BreakableHolders();
            RosaryStrings();
            RosaryCaches();
        }

        /// <summary>
        /// Logs breakables, such as craw nests
        /// </summary>
        private static void Breakables()
        {
            Breakable[] breakables = Shared.GetObjects<Breakable>();
            foreach (Breakable breakable in breakables)
            {
                MinMaxInt rosaries = breakable.smallGeoDrops;
                MinMaxInt shells = breakable.mediumGeoDrops;
                MinMaxInt pearls = breakable.largeGeoDrops;
                MinMaxInt shards = breakable.shellShardDrops;

                List<string> lootDrops = new List<string>();
                if (rosaries.End > 0)
                {
                    lootDrops.Add($"{rosaries.Start}-{rosaries.End} Rosaries");
                }
                if (shells.End > 0)
                {
                    lootDrops.Add($"{shells.Start}-{shells.End} Shell Rosaries");
                }
                if (pearls.End > 0)
                {
                    lootDrops.Add($"{pearls.Start}-{pearls.End} Pearl Rosaries");
                }
                if (shards.End > 0)
                {
                    lootDrops.Add($"{shards.Start}-{shards.End} Shell Shards");
                }

                Shared.LogLootable(breakable.gameObject, lootDrops);
            }
        }

        /// <summary>
        /// Logs breakable holders, such as shell statues
        /// </summary>
        private static void BreakableHolders()
        {
            BreakableHolder[] holders = Shared.GetObjects<BreakableHolder>();
            foreach (BreakableHolder holder in holders)
            {
                int totalHits = holder.totalHits;
                int amountPerHit = holder.payoutPerHit;
                int totalAmount = totalHits * amountPerHit + holder.finalPayout;
                GameObject prefab = Probability.GetRandomGameObjectByProbability(holder.holdingGameObjects);
                string lootType = Shared.GetLootType(prefab);

                List<string> lootDrops = new List<string>()
                {
                    $"{totalAmount} {lootType}"
                };

                Shared.LogLootable(holder.gameObject, lootDrops);
            }
        }

        /// <summary>
        /// Logs rosary strings hanging from ceilings
        /// </summary>
        private static void RosaryStrings()
        {
            RosaryCacheString[] strings = Shared.GetObjects<RosaryCacheString>();
            foreach (RosaryCacheString rosaryString in strings)
            {
                List<FlintObject> flingObjects = rosaryString.flingObjects;
                Dictionary<string, int> map = new Dictionary<string, int>();
                foreach (FlintObject rosary in flingObjects)
                {
                    string lootType = Shared.GetLootType(rosary.Obj);
                    if (!map.ContainsKey(lootType))
                    {
                        map.Add(lootType, 0);
                    }

                    map[lootType]++;
                }

                List<string> lootDrops = new List<string>();
                foreach (string key in map.Keys)
                {
                    int amount = map[key];
                    lootDrops.Add($"{amount} {key}");
                }

                Shared.LogLootable(rosaryString.gameObject, lootDrops);
            }
        }

        /// <summary>
        /// Logs caches of rosaries
        /// </summary>
        private static void RosaryCaches()
        {
            RosaryCache[] caches = Shared.GetObjects<RosaryCache>()
                                            .Where(x => x.GetType() != typeof(RosaryCacheString))
                                            .ToArray();
            foreach (RosaryCache cache in caches)
            {
                int totalHits = cache.hitStates.Count;
                FlingUtils.Config[] flingOnStateChange = cache.flingOnStateChange;
                Dictionary<string, List<Tuple<int, int>>> map = new Dictionary<string, List<Tuple<int, int>>>();
                foreach (FlingUtils.Config rosary in flingOnStateChange)
                {
                    string lootType = Shared.GetLootType(rosary.Prefab);
                    if (!map.ContainsKey(lootType))
                    {
                        map.Add(lootType, new List<Tuple<int, int>>());
                    }

                    map[lootType].Add(new Tuple<int, int>(rosary.AmountMin, rosary.AmountMax));
                }

                List<string> lootDrops = new List<string>();
                foreach (string key in map.Keys)
                {
                    int amountMin = 0;
                    int amountMax = 0;
                    foreach (Tuple<int, int> tuple in map[key])
                    {
                        amountMin += tuple.Item1;
                        amountMax += tuple.Item2;
                    }

                    lootDrops.Add($"{amountMin}-{amountMax} {key}");
                }

                Shared.LogLootable(cache.gameObject, lootDrops);
            }
        }
    }
}