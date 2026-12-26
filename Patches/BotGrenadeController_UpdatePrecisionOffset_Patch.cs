using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace NerfBotGrenades;

/// <summary>
/// <see cref="BotGrenadeController.ToThrowDirection"/> is inlined into its callers on IL2CPP, so a patch on it never runs.
/// This scales the offset it adds to the throw direction instead, right after the game rolls a new one for the next throw.
/// </summary>
internal sealed class BotGrenadeController_UpdatePrecisionOffset_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(BotGrenadeController)
            .GetMethod(nameof(BotGrenadeController.UpdatePrecisionOffset));
    }

    [PatchPostfix]
    public static void Postfix(BotGrenadeController __instance)
    {
        Vector3 original = __instance._precisionOffset;
        __instance._precisionOffset = original * NerfBotGrenades_Plugin.Multiplier.Value;

#if DEBUG
        NerfBotGrenades_Plugin.PluginLogger.LogWarning($"Modified grenade offset: {__instance._precisionOffset}, original: {original}");
#endif
    }
}
