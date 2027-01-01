using UnityEngine;
using Chirpy.Input;

public class ChirpyInputExample : MonoBehaviour
{
    private void Update()
    {
        // This uses the new action.WasPerformedThisFrame
        if (Controller.InputPerformed(ControlSettings.KeyAction.Select))
        {
            // Do something
        }

        // This is like the old "Input.GetKey" (action.IsPressed)
        if (Controller.Input(ControlSettings.KeyAction.Select))
        {
            // Do something
        }

        // This is like the old "Input.GetKeyDown" (action.WasPressedThisFrame)
        if (Controller.InputDown(ControlSettings.KeyAction.Select))
        {
            // Do something
        }

        // This is like the old "Input.GetKeyUp" (action.WasReleasedThisFrame)
        if (Controller.InputUp(ControlSettings.KeyAction.Select))
        {
            // Do something
        }
    }
}
