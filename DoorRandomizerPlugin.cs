using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using DrakiaXYZ.DoorRandomizer.VersionChecker;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace DrakiaXYZ.DoorRandomizer
{
    [BepInPlugin("xyz.drakia.doorrandomizer", "DrakiaXYZ-DoorRandomizer", "1.9.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class DoorRandomizerPlugin : BasePlugin
    {
        internal static ManualLogSource LogSource { get; private set; }

        public override void Load()
        {
            LogSource = Log;

            if (!TarkovVersion.CheckEftVersion(Log, MetadataHelper.GetMetadata(this), Config))
            {
                // Don't throw here, BepInEx 6 drops a plugin that throws in Load and the config menu error would never be shown
                return;
            }

            new DoorRandomizerPatch().Enable();
        }
    }

    internal class DoorRandomizerPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted));
        }

        [PatchPrefix]
        public static void PatchPrefix()
        {
            DoorRandomizerComponent.Enable();
        }
    }
}
