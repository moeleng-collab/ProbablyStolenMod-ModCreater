#nullable disable
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

/// <summary>
/// Raises the evaporator quality soft cap for enhanced modules installed on an evaporator.
/// Scanner 5 refuses reflection-external, so nested closure lookup uses AccessTools.TypeByName
/// with a literal type name (ClassifyLiteralTypeName) instead of GetMethods/GetField on a computed Type.
/// Behavior is unchanged: Math.Clamp(..., 0, 100) becomes Math.Clamp(..., 0, EvaporatorQualityCap(machine)).
/// </summary>
[HarmonyPatch]
internal static class ModuleCrafterEvaporatorPatch
{
    // Compiler-generated closure that captures MachineEvaporator.machine on the night quality path.
    private const string EvaporatorClosureTypeName = "MachineEvaporator+<>c__DisplayClass0_0";
    private const string EvaporatorQualityMethodName = "<Evaporator>b__7";

    private static IEnumerable<MethodBase> TargetMethods()
    {
        Type nested = AccessTools.TypeByName(EvaporatorClosureTypeName);
        if (nested == null)
        {
            yield break;
        }

        MethodInfo method = AccessTools.Method(
            nested,
            EvaporatorQualityMethodName,
            new[] { typeof(GameItem), typeof(GameInventory), typeof(SlotMarker) });
        if (method != null)
        {
            yield return method;
        }
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        List<CodeInstruction> codes = new List<CodeInstruction>(instructions);
        FieldInfo machineField = AccessTools.Field(AccessTools.TypeByName(EvaporatorClosureTypeName), "machine");
        if (machineField == null)
        {
            return codes;
        }

        MethodInfo qualityCap = AccessTools.Method(typeof(ModuleCrafterEnhanceState), nameof(ModuleCrafterEnhanceState.EvaporatorQualityCap));
        MethodInfo intClamp = AccessTools.Method(typeof(Math), nameof(Math.Clamp), new[] { typeof(int), typeof(int), typeof(int) });
        List<CodeInstruction> output = new List<CodeInstruction>(codes.Count + 2);
        bool patched = false;
        foreach (CodeInstruction instruction in codes)
        {
            if (!patched && instruction.Calls(intClamp) && output.Count > 0 && IsInt32(output[output.Count - 1], 100))
            {
                output.RemoveAt(output.Count - 1);
                output.Add(new CodeInstruction(OpCodes.Ldarg_0));
                output.Add(new CodeInstruction(OpCodes.Ldfld, machineField));
                output.Add(new CodeInstruction(OpCodes.Call, qualityCap));
                patched = true;
            }

            output.Add(instruction);
        }

        if (patched)
        {
            ModuleCrafterMod.LogMsg("Evaporator quality cap patched in " + original.Name + ".");
        }

        return output;
    }

    private static bool IsInt32(CodeInstruction instruction, int value)
    {
        if (instruction.opcode == OpCodes.Ldc_I4)
        {
            return (int)instruction.operand == value;
        }

        if (instruction.opcode == OpCodes.Ldc_I4_S)
        {
            return Convert.ToInt32(instruction.operand) == value;
        }

        return false;
    }
}
