using System;
using Assets.Scripts.Objects;
using HarmonyLib;
using StationeersMods.Interface;
using UnityEngine;

namespace LogicWorldCoordinates;

[StationeersMod(ModId, DisplayName, Version)]
public sealed class LogicWorldCoordinatesMod : ModBehaviour
{
    public const string ModId = "com.james.logicworldcoordinates";
    public const string DisplayName = "Logic World Coordinates";
    public const string Version = "0.1.0";

    private Harmony _harmony;

    public override void OnLoaded(ContentHandler contentHandler)
    {
        base.OnLoaded(contentHandler);

        try
        {
            CoordinateLogic.RegisterConstants();

            _harmony = new Harmony(ModId);
            int patchedMethods = DevicePatchInstaller.Install(_harmony);

            Prefab.OnPrefabsLoaded += OnPrefabsLoaded;
            Log($"Loaded. Registered WorldPositionX/Y/Z and patched {patchedMethods} device logic methods.");
        }
        catch (Exception exception)
        {
            LogError("Failed during mod initialization", exception);
        }
    }

    private void OnPrefabsLoaded()
    {
        try
        {
            int patchedMethods = DevicePatchInstaller.Install(_harmony);
            if (patchedMethods > 0)
            {
                Log($"Patched {patchedMethods} additional device logic methods after prefab loading.");
            }
        }
        catch (Exception exception)
        {
            LogError("Failed while refreshing device compatibility", exception);
        }
    }

    private void OnDestroy()
    {
        Prefab.OnPrefabsLoaded -= OnPrefabsLoaded;
        _harmony?.UnpatchSelf();
        DevicePatchInstaller.Reset();
        CoordinateLogic.UnregisterConstants();
    }

    internal static void Log(string message)
    {
        Debug.unityLogger.Log(LogType.Log, $"[LogicWorldCoordinates] {message}");
    }

    internal static void LogWarning(string message)
    {
        Debug.unityLogger.Log(LogType.Warning, $"[LogicWorldCoordinates] {message}");
    }

    internal static void LogError(string message, Exception exception = null)
    {
        string details = exception == null ? message : $"{message}: {exception}";
        Debug.unityLogger.Log(LogType.Error, $"[LogicWorldCoordinates] {details}");
    }
}
