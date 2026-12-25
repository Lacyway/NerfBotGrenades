using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

namespace NerfBotGrenades;

[BepInPlugin("com.lacyway.nbg", "NerfBotGrenades", "1.4.0")]
[BepInDependency("com.sptushonka.core")]
internal class NerfBotGrenades_Plugin : BasePlugin
{
    internal static ManualLogSource PluginLogger;
    internal static ConfigEntry<float> Multiplier;

    public override void Load()
    {
        PluginLogger = Log;
        PluginLogger.LogInfo($"{nameof(NerfBotGrenades_Plugin)} has been loaded.");

        Multiplier = Config.Bind("1. Settings", "Multiplier", 0f, new ConfigDescription("The multiplier to bots inaccuracy with grenades",
            new AcceptableValueRange<float>(0f, 10f)));

        new BotGrenadeController_UpdatePrecisionOffset_Patch().Enable();
    }
}
