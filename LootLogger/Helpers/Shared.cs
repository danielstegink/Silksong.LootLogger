using GlobalSettings;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace LootLogger.Helpers
{
    public static class Shared
    {
        /// <summary>
        /// Gets a list of all instances of the given type in the current scene
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T[] GetObjects<T>() where T : UnityEngine.Object
        {
            return UnityEngine.Object.FindObjectsByType<T>(UnityEngine.FindObjectsSortMode.InstanceID).ToArray();
        }

        /// <summary>
        /// Logs the loot metrics for the given object
        /// </summary>
        /// <param name="gameObject"></param>
        /// <param name="lootDrops"></param>
        public static void LogLootable(GameObject gameObject, List<string> lootDrops)
        {
            string name = GetObjectPath(gameObject);
            if (lootDrops.Count > 0)
            {
                LootLogger.instance.Log($"{name}: {string.Join(", ", lootDrops)}");
            }
        }

        /// <summary>
        /// Returns the full nested path of a game object
        /// </summary>
        /// <param name="gameObject"></param>
        /// <returns></returns>
        internal static string GetObjectPath(GameObject gameObject)
        {
            string name = gameObject.name;
            Transform? parent = gameObject.transform.parent;
            while (parent != null)
            {
                GameObject parentObject = parent.gameObject;
                if (parentObject == null)
                {
                    parent = null;
                }
                else
                {
                    name = $@"{parent.name}\{name}";
                    parent = parent.parent;
                }
            }

            return name;
        }

        /// <summary>
        /// Gets what type of loot the GameObject is
        /// </summary>
        /// <param name="gameObject"></param>
        /// <returns></returns>
        internal static string GetLootType(GameObject gameObject)
        {
            List<string> bigRosarySubstrings = new List<string>()
            {
                "rosary bead large"
            };
            if (gameObject == Gameplay.LargeGeoPrefab ||
                bigRosarySubstrings.Any(x => gameObject.name.Contains(x)))
            {
                return "Pearl Rosaries";
            }

            List<string> mediumRosarySubstrings = new List<string>()
            {
                "rosary bead medium"
            };
            if (gameObject == Gameplay.MediumGeoPrefab ||
                mediumRosarySubstrings.Any(x => gameObject.name.Contains(x)))
            {
                return "Shell Rosaries";
            }

            List<string> rosarySubstrings = new List<string>()
            {
                "rosary bead"
            };
            if (gameObject == Gameplay.SmallGeoPrefab ||
                rosarySubstrings.Any(x => gameObject.name.Contains(x)))
            {
                return "Rosaries";
            }

            if (Gameplay.IsShellShardPrefab(gameObject))
            {
                return "Shell Shards";
            }
            else
            {
                LootLogger.instance.Log($"Loot type {gameObject.name} not recognized");
                return "Unknown";
            }
        }
    }
}