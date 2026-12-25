using Comfort.Common;
using EFT;
using EFT.Interactive;
using System;
using UnityEngine;

namespace DrakiaXYZ.DoorRandomizer
{
    internal class DoorRandomizerComponent : MonoBehaviour
    {
        public DoorRandomizerComponent(IntPtr pointer) : base(pointer)
        {
        }

        public void Awake()
        {
            int doorCount = 0;
            int changedCount = 0;
            int invalidStateCount = 0;
            int inoperableCount = 0;
            int invalidLayerCount = 0;

            foreach (Door door in FindObjectsByType<Door>(FindObjectsInactive.Exclude))
            {
                doorCount++;

                // We don't support doors that don't start open/closed
                if (door.DoorState != EDoorState.Open && door.DoorState != EDoorState.Shut)
                {
                    invalidStateCount++;
                    continue;
                }

                // We don't support non-operatable doors
                if (!door.Operatable || !door.enabled)
                {
                    inoperableCount++;
                    continue;
                }

                // We don't support doors that aren't on the "Interactive" layer
                if (door.gameObject.layer != LayersMaskController.InteractiveLayer)
                {
                    invalidLayerCount++;
                    continue;
                }

                // Have a 50% chance to change the initial state of the door
                if (UnityEngine.Random.Range(0, 100) < 50)
                {
                    changedCount++;
                    door.DoorState = (door.InitialDoorState == EDoorState.Open ? EDoorState.Shut : EDoorState.Open);

                    // Trigger "OnEnable" to make sure the properties are set correctly for interaction
                    door.OnEnable();
                }
            }

            DoorRandomizerPlugin.LogSource.LogDebug($"Total Doors: {doorCount}");
            DoorRandomizerPlugin.LogSource.LogDebug($"Changed Doors: {changedCount}");
            DoorRandomizerPlugin.LogSource.LogDebug($"Invalid State Doors: {invalidStateCount}");
            DoorRandomizerPlugin.LogSource.LogDebug($"Inoperable Doors: {inoperableCount}");
            DoorRandomizerPlugin.LogSource.LogDebug($"Invalid Layer Doors: {invalidLayerCount}");
        }

        public static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated)
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.gameObject.AddComponent<DoorRandomizerComponent>();
            }
        }
    }
}
