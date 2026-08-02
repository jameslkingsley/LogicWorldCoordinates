using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts.Objects.Motherboards;
using Assets.Scripts.Objects.Pipes;
using HarmonyLib;

namespace LogicWorldCoordinates;

internal static class DevicePatchInstaller
{
    private static readonly object PatchLock = new object();
    private static readonly HashSet<MethodBase> PatchedMethods = new HashSet<MethodBase>();

    private static readonly Type[] LogicMethodParameters = { typeof(LogicType) };
    private static readonly HarmonyMethod CanLogicReadPrefix = new HarmonyMethod(
        typeof(DevicePatchInstaller), nameof(PrefixCanLogicRead));
    private static readonly HarmonyMethod GetLogicValuePrefix = new HarmonyMethod(
        typeof(DevicePatchInstaller), nameof(PrefixGetLogicValue));

    internal static int Install(Harmony harmony)
    {
        if (harmony == null)
        {
            return 0;
        }

        lock (PatchLock)
        {
            int patchedCount = 0;
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (Type type in GetLoadableTypes(assembly))
                {
                    if (type == null || !typeof(Device).IsAssignableFrom(type))
                    {
                        continue;
                    }

                    patchedCount += PatchMethod(
                        harmony,
                        FindLogicMethod(type, nameof(Device.CanLogicRead), typeof(bool)),
                        CanLogicReadPrefix);
                    patchedCount += PatchMethod(
                        harmony,
                        FindLogicMethod(type, nameof(Device.GetLogicValue), typeof(double)),
                        GetLogicValuePrefix);
                }
            }

            return patchedCount;
        }
    }

    internal static void Reset()
    {
        lock (PatchLock)
        {
            PatchedMethods.Clear();
        }
    }

    private static MethodInfo FindLogicMethod(Type type, string name, Type returnType)
    {
        MethodInfo method = type.GetMethod(
            name,
            BindingFlags.Instance | BindingFlags.Public,
            binder: null,
            types: LogicMethodParameters,
            modifiers: null);

        return method?.ReturnType == returnType ? method : null;
    }

    private static int PatchMethod(Harmony harmony, MethodInfo method, HarmonyMethod prefix)
    {
        if (method == null || method.IsAbstract || !PatchedMethods.Add(method))
        {
            return 0;
        }

        try
        {
            harmony.Patch(method, prefix: prefix);
            return 1;
        }
        catch (Exception exception)
        {
            PatchedMethods.Remove(method);
            LogicWorldCoordinatesMod.LogWarning(
                $"Could not patch {method.DeclaringType?.FullName}.{method.Name}: {exception.Message}");
            return 0;
        }
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            List<Type> types = new List<Type>();
            foreach (Type type in exception.Types)
            {
                if (type != null)
                {
                    types.Add(type);
                }
            }

            return types;
        }
        catch (Exception)
        {
            return Array.Empty<Type>();
        }
    }

    // __0 binds by argument index, so this remains compatible with overrides that
    // name the LogicType parameter differently.
    private static bool PrefixCanLogicRead(LogicType __0, ref bool __result)
    {
        if (!CoordinateLogic.IsWorldPosition(__0))
        {
            return true;
        }

        __result = true;
        return false;
    }

    private static bool PrefixGetLogicValue(Device __instance, LogicType __0, ref double __result)
    {
        if (!CoordinateLogic.IsWorldPosition(__0))
        {
            return true;
        }

        __result = CoordinateLogic.Read(__instance, __0);
        return false;
    }
}
