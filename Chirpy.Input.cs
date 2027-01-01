using UnityEngine;
using UnityEngine.InputSystem;
using static ControlSettings;

namespace Chirpy.Input
{
    public static class Controller
    {
        public static bool InputPerformed(KeyAction keyAction)
        {
            InputActionReference input = GetInput(keyAction);
            if (input == null) { return false; }
            return input.action.WasPerformedThisFrame();
        }

        public static bool Input(KeyAction keyAction)
        {
            InputActionReference input = GetInput(keyAction);
            if (input == null) { return false; }
            return input.action.IsPressed();
        }

        public static bool InputDown(KeyAction keyAction)
        {
            InputActionReference input = GetInput(keyAction);
            if (input == null) { return false; }
            return input.action.WasPressedThisFrame();
        }

        public static bool InputUp(KeyAction keyAction)
        {
            InputActionReference input = GetInput(keyAction);
            if (input == null) { return false; }
            return input.action.WasReleasedThisFrame();
        }
    }
}
