# Unity-Old-School-Input
Use Unity's 'New Input System' like the old one.

This gives you all the advantages of the new input system (such as easily rebindable keys etc), while still allowing you to simply check for input with an if statement and a single line of code.

## Examples
```csharp
using Chirpy.Input;
using UnityEngine;

public class ExampleClass : MonoBehaviour

private void Update()
{
    // This uses the new action.WasPerformedThisFrame
    if (Controller.InputPerformed(ControlSettings.KeyAction.Escape))
    {
        // Do something
    }

    // This is like the old "Input.GetKey" (action.IsPressed)
    if (Controller.Input(ControlSettings.KeyAction.Escape))
    {
        // Do something
    }

    // This is like the old "Input.GetKeyDown" (action.WasPressedThisFrame)
    if (Controller.InputDown(ControlSettings.KeyAction.Escape))
    {
        // Do something
    }

    // This is like the old "Input.GetKeyUp" (action.WasReleasedThisFrame)
    if (Controller.InputUp(ControlSettings.KeyAction.Escape))
    {
        // Do something
    }
}
```

## How to set up

1. Set up your actions using the new input system.
2. Add the ControlSettings class to your scene and assign the InputActionAsset.
3. Add a KeyAction (Enum) in ControlSettings for each of your actions.
4. Map the KeyActions to the InputActionReference in the Keybinding array of ControlSettings.
5. Now you can check for input with one line anywhere in your project, using the static Controller.

## About Me

I go by MadChirpy and I'm a indie game developer and content creator. I stream on [Twitch](https://www.twitch.tv/madchirpy), post videos on [YouTube](https://www.youtube.com/@MadChirpy), and I'm currently working on a point-and-click adventure called [Shroud of Gloom](https://store.steampowered.com/app/3453420/Shroud_of_Gloom/).
