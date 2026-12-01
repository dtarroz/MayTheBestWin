// ============================================================================
// Shim de compatibilité CrossPlatformInput pour Unity 6000 (2026).
//
// Les Standard Assets de Unity 2017 utilisent UnityStandardAssets.CrossPlatformInput,
// qui repose sur UnityEngine.EventSystems / UnityEngine.UI (retirés/modularisés
// dans Unity 6000) et ne compile plus.
// Ce shim (dans Assets/Plugins, compilé avant toutes les autres assemblies)
// remplace l'original et redirige les appels vers UnityEngine.Input.
// Le dossier Assets/Standard Assets/CrossPlatformInput d'origine a été supprimé.
// ============================================================================
using System.Collections.Generic;
using UnityEngine;

namespace UnityStandardAssets.CrossPlatformInput
{
    public static class CrossPlatformInputManager
    {
        static readonly Dictionary<string, float> s_Axes = new Dictionary<string, float>();
        static readonly Dictionary<string, bool> s_Buttons = new Dictionary<string, bool>();

        public static float GetAxis(string name)
        {
            if (s_Axes.TryGetValue(name, out float v))
                return v;
            return Input.GetAxis(name);
        }

        public static float GetAxisRaw(string name) => Input.GetAxisRaw(name);

        public static bool GetButton(string name)
        {
            if (s_Buttons.TryGetValue(name, out bool b))
                return b;
            return Input.GetButton(name);
        }

        public static bool GetButtonDown(string name) => Input.GetButtonDown(name);

        public static bool GetButtonUp(string name) => Input.GetButtonUp(name);

        public static bool AxisExists(string name)
        {
            return s_Axes.ContainsKey(name);
        }

        public static void RegisterVirtualAxis(VirtualAxis axis) { /* no-op shim */ }
        public static void UnRegisterVirtualAxis(VirtualAxis axis) { /* no-op shim */ }
        public static VirtualAxis VirtualAxisReference(string name) { return null; }

        public static void RegisterVirtualButton(VirtualButton button) { /* no-op shim */ }
        public static void UnRegisterVirtualButton(VirtualButton button) { /* no-op shim */ }

        public static void SetAxis(string name, float value) => s_Axes[name] = value;
        public static void SetAxisPositive(string name) { }
        public static void SetAxisNegative(string name) { }
        public static void SetAxisZero(string name) { if (s_Axes.ContainsKey(name)) s_Axes[name] = 0f; }
        public static void SetButtonDown(string name) { s_Buttons[name] = true; }
        public static void SetButtonUp(string name) { if (s_Buttons.ContainsKey(name)) s_Buttons[name] = false; }
        public static void SetVirtualMousePositionX(float x) { }
        public static void SetVirtualMousePositionY(float y) { }
        public static void SetVirtualMousePositionZ(float z) { }

        public class VirtualAxis { public VirtualAxis(string name) { } }
        public class VirtualButton { public VirtualButton(string name) { } }
    }
}
