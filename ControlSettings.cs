using UnityEngine;
using UnityEngine.InputSystem;

public class ControlSettings : MonoBehaviour
{
    public static ControlSettings Instance;
    [SerializeField] private InputActionAsset actions;
    public enum KeyAction { Escape, Select, Deselect, Skip }
    public Keybinding[] Keybindings;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }

        LoadKeybindings();
    }
    
    public static InputActionReference GetInput(KeyAction keyAction)
    {
        if (ControlSettings.Instance == null) { return null; }
        Keybinding keybinding = ControlSettings.Instance.GetKeybinding(keyAction);

        if (keybinding == null) { return null; }

        var inputAction = keybinding.InputAction;
        return inputAction;
    }

    private Keybinding GetKeybinding(KeyAction keyAction)
    {
        foreach (var binding in Keybindings)
        {
            if (binding.KeyAction == keyAction)
            {
                return binding;
            }
        }

        return null;
    }

    private void LoadKeybindings()
    {
        var rebinds = PlayerPrefs.GetString("Rebinds");
        if (!string.IsNullOrEmpty(rebinds))
        {
            actions.LoadBindingOverridesFromJson(rebinds);
        }

        for (int i = 0; i < Keybindings.Length; i++)
        {
            Keybindings[i].InputAction.action.Enable();
        }
    }

    public void SaveKeybindings()
    {
        var rebinds = actions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("Rebinds", rebinds);
    }
}

[System.Serializable]
public class Keybinding
{
    public ControlSettings.KeyAction KeyAction;
    public InputActionReference InputAction;
}