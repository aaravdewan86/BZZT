using System;
using UnityEngine;

namespace BZZT.Input
{
    // GameObject holding this script must be named exactly "VolumeInputManager" —
    // BzztPlayerActivity.kt calls UnityPlayer.UnitySendMessage("VolumeInputManager", ...)
    // by that literal name, so renaming the GameObject breaks native-to-Unity delivery silently.
    public class VolumeInputManager : MonoBehaviour
    {
        public static VolumeInputManager Instance { get; private set; }

        public event Action OnLightPulse;
        public event Action OnHeavyPulse;

        private void Awake()
        {
            Instance = this;
        }

        // Invoked by native Android via UnitySendMessage. Payload is one of:
        // "UP_DOWN", "UP_UP", "DOWN_DOWN", "DOWN_UP" (key + action).
        public void OnNativeVolumeEvent(string payload)
        {
            switch (payload)
            {
                case "UP_DOWN":
                    OnLightPulse?.Invoke();
                    break;
                case "DOWN_DOWN":
                    OnHeavyPulse?.Invoke();
                    break;
                // *_UP (key release) payloads are received but unused until Sprint 2.
            }
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.UpArrow))
            {
                OnLightPulse?.Invoke();
            }
            else if (UnityEngine.Input.GetKeyDown(KeyCode.DownArrow))
            {
                OnHeavyPulse?.Invoke();
            }
        }
#endif
    }
}
