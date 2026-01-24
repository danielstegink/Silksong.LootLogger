using HarmonyLib;
using System;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace LootLogger.Helpers
{
    [HarmonyPatch(typeof(HealthManager), "Awake")]
    public static class HealthManager_Awake
    {
        [HarmonyPostfix]
        public static void Postfix(HealthManager __instance)
        {
            List<string> lootDrops = new List<string>();
            if (__instance.smallGeoDrops > 0)
            {
                lootDrops.Add($"{__instance.smallGeoDrops} Rosaries");
            }
            if (__instance.mediumGeoDrops > 0)
            {
                lootDrops.Add($"{__instance.mediumGeoDrops} Shell Rosaries");
            }
            if (__instance.largeGeoDrops > 0)
            {
                lootDrops.Add($"{__instance.largeGeoDrops} Pearl Rosaries");
            }
            if (__instance.shellShardDrops > 0)
            {
                lootDrops.Add($"{__instance.shellShardDrops} Shell Shards");
            }

            Shared.LogLootable(__instance.gameObject, lootDrops);
        }
    }
}