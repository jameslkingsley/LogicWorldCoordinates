using System;
using System.Collections.Generic;
using Assets.Scripts.Objects.Electrical;
using Assets.Scripts.Objects.Motherboards;
using Assets.Scripts.Objects.Pipes;
using UnityEngine;

namespace LogicWorldCoordinates;

internal static class CoordinateLogic
{
    // LogicType is backed by ushort. These values are deliberately far above the
    // current vanilla range and are documented so other mods can avoid collisions.
    internal const ushort WorldPositionXValue = 60000;
    internal const ushort WorldPositionYValue = 60001;
    internal const ushort WorldPositionZValue = 60002;

    internal const string WorldPositionXName = "WorldPositionX";
    internal const string WorldPositionYName = "WorldPositionY";
    internal const string WorldPositionZName = "WorldPositionZ";

    private static readonly object ConstantsLock = new object();
    private static bool _registered;
    private static bool _addedWorldPositionX;
    private static bool _addedWorldPositionY;
    private static bool _addedWorldPositionZ;

    internal static bool IsWorldPosition(LogicType logicType)
    {
        ushort value = (ushort)logicType;
        return value == WorldPositionXValue || value == WorldPositionYValue || value == WorldPositionZValue;
    }

    internal static double Read(Device device, LogicType logicType)
    {
        Vector3 position = device.Position;
        return (ushort)logicType switch
        {
            WorldPositionXValue => position.x,
            WorldPositionYValue => position.y,
            WorldPositionZValue => position.z,
            _ => 0d
        };
    }

    internal static void RegisterConstants()
    {
        lock (ConstantsLock)
        {
            if (_registered)
            {
                return;
            }

            List<ProgrammableChip.Constant> constants = new List<ProgrammableChip.Constant>(
                ProgrammableChip.AllConstants ?? Array.Empty<ProgrammableChip.Constant>());

            _addedWorldPositionX = AddConstant(constants, WorldPositionXName, WorldPositionXValue, "The unrounded world-space X coordinate of a network device");
            _addedWorldPositionY = AddConstant(constants, WorldPositionYName, WorldPositionYValue, "The unrounded world-space Y coordinate of a network device");
            _addedWorldPositionZ = AddConstant(constants, WorldPositionZName, WorldPositionZValue, "The unrounded world-space Z coordinate of a network device");

            ProgrammableChip.AllConstants = constants.ToArray();
            _registered = true;
        }
    }

    internal static void UnregisterConstants()
    {
        lock (ConstantsLock)
        {
            if (!_registered || ProgrammableChip.AllConstants == null)
            {
                return;
            }

            List<ProgrammableChip.Constant> constants = new List<ProgrammableChip.Constant>(ProgrammableChip.AllConstants.Length);
            foreach (ProgrammableChip.Constant constant in ProgrammableChip.AllConstants)
            {
                if (!IsConstantAddedByUs(constant))
                {
                    constants.Add(constant);
                }
            }

            ProgrammableChip.AllConstants = constants.ToArray();
            _registered = false;
            _addedWorldPositionX = false;
            _addedWorldPositionY = false;
            _addedWorldPositionZ = false;
        }
    }

    private static bool AddConstant(
        List<ProgrammableChip.Constant> constants,
        string name,
        ushort value,
        string description)
    {
        for (int index = 0; index < constants.Count; index++)
        {
            ProgrammableChip.Constant existing = constants[index];
            if (!string.Equals(existing.Literal, name, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (existing.Value != value)
            {
                throw new InvalidOperationException(
                    $"IC10 constant {name} is already registered with value {existing.Value}; expected {value}.");
            }

            return false;
        }

        foreach (ProgrammableChip.Constant existing in constants)
        {
            if (existing.Value == value)
            {
                LogicWorldCoordinatesMod.LogWarning(
                    $"IC10 constant value {value} is also used by {existing.Literal}. World-coordinate reads may conflict with another mod.");
            }
        }

        constants.Add(new ProgrammableChip.Constant(name, description, value));
        return true;
    }

    private static bool IsConstantAddedByUs(ProgrammableChip.Constant constant)
    {
        return (_addedWorldPositionX && string.Equals(constant.Literal, WorldPositionXName, StringComparison.OrdinalIgnoreCase) && constant.Value == WorldPositionXValue) ||
               (_addedWorldPositionY && string.Equals(constant.Literal, WorldPositionYName, StringComparison.OrdinalIgnoreCase) && constant.Value == WorldPositionYValue) ||
               (_addedWorldPositionZ && string.Equals(constant.Literal, WorldPositionZName, StringComparison.OrdinalIgnoreCase) && constant.Value == WorldPositionZValue);
    }
}
