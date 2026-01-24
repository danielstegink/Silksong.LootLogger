using BepInEx;
using HarmonyLib;
using LootLogger.Helpers;
using System.Collections.Generic;
using System.Text;
using TeamCherry.SharedUtils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LootLogger;

[BepInAutoPlugin(id: "io.github.danielstegink.lootlogger")]
public partial class LootLogger : BaseUnityPlugin
{
    /// <summary>
    /// Static instance for ease of reference
    /// </summary>
    internal static LootLogger instance;

    private void Awake()
    {
        // Put your initialization logic here
        instance = this;

        Harmony harmony = new Harmony(Id);
        harmony.PatchAll();

        SceneManager.sceneLoaded += OnSceneLoaded;

        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }

    /// <summary>
    /// Whenever you enter a new scene, logs which breakables and enemies drop loot
    /// </summary>
    /// <param name="arg0"></param>
    /// <param name="arg1"></param>
    private void OnSceneLoaded(Scene arg0, LoadSceneMode arg1)
    {
        Log($"New scene: {arg0.name}");

        Log($"Breakables");
        LogBreakables.Log();

        Log($"Enemies");
        //LogEnemies.Log();
        // We'll log them a little later with a HarmonyPatch; HealthManagers get spawned/de-spawned later than objects
    }

    /// <summary>
    /// Shared logger for external classes
    /// </summary>
    /// <param name="message"></param>
    internal void Log(string message)
    {
        Logger.LogInfo(message);
    }
}