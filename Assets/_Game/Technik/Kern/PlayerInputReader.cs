using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Liest Tastatur, Maus und Controller und stellt die Eingaben bereit.
/// Die Tastenbelegung steht direkt hier im Code, damit keine Extra-Datei nötig ist.
/// </summary>
public class PlayerInputReader : MonoBehaviour
{
    InputAction move;
    InputAction lookMouse;
    InputAction lookStick;
    InputAction roll;
    InputAction sprint;

    /// <summary>Laufrichtung, -1 bis 1 je Achse.</summary>
    public Vector2 Move => move.ReadValue<Vector2>();
    /// <summary>Mausbewegung in Pixeln seit dem letzten Frame.</summary>
    public Vector2 LookMouse => lookMouse.ReadValue<Vector2>();
    /// <summary>Rechter Stick, -1 bis 1 je Achse.</summary>
    public Vector2 LookStick => lookStick.ReadValue<Vector2>();
    public bool RollPressed => roll.WasPressedThisFrame();
    public bool SprintHeld => sprint.IsPressed();

    void Awake()
    {
        move = new InputAction("Move", InputActionType.Value);
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        move.AddBinding("<Gamepad>/leftStick");

        lookMouse = new InputAction("LookMouse", InputActionType.Value, "<Mouse>/delta");
        lookStick = new InputAction("LookStick", InputActionType.Value, "<Gamepad>/rightStick");

        roll = new InputAction("Roll", InputActionType.Button, "<Keyboard>/space");
        roll.AddBinding("<Gamepad>/buttonEast");

        sprint = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
        sprint.AddBinding("<Gamepad>/leftStickPress");
    }

    void OnEnable()
    {
        move.Enable();
        lookMouse.Enable();
        lookStick.Enable();
        roll.Enable();
        sprint.Enable();
    }

    void OnDisable()
    {
        move.Disable();
        lookMouse.Disable();
        lookStick.Disable();
        roll.Disable();
        sprint.Disable();
    }

    void OnDestroy()
    {
        move.Dispose();
        lookMouse.Dispose();
        lookStick.Dispose();
        roll.Dispose();
        sprint.Dispose();
    }
}
