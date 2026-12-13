using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Kamera hinter dem Helden. Maus oder rechter Stick drehen sie.
/// Steht eine Wand im Weg, rückt die Kamera näher heran.
/// </summary>
public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public PlayerInputReader input;

    [Header("Position")]
    [Tooltip("Punkt am Helden, um den sich die Kamera dreht (Schulterhöhe).")]
    public Vector3 targetOffset = new Vector3(0f, 1.6f, 0f);
    public float distance = 5f;
    public float minDistance = 0.6f;
    [Tooltip("Wie weich die Kamera dem Helden folgt.")]
    public float followSmoothing = 15f;

    [Header("Steuerung")]
    public float mouseSensitivity = 0.12f;
    [Tooltip("Grad pro Sekunde bei voll ausgelenktem Stick.")]
    public float stickSensitivity = 180f;
    public float minPitch = -30f;
    public float maxPitch = 70f;

    [Header("Kollision")]
    public float collisionRadius = 0.25f;

    float yaw;
    float pitch = 15f;
    float currentDistance;
    Vector3 pivot;

    void Start()
    {
        if (target != null)
        {
            yaw = target.eulerAngles.y;
            pivot = target.position + targetOffset;
        }
        currentDistance = distance;
        SetCursorLocked(true);
    }

    void LateUpdate()
    {
        if (target == null || input == null)
            return;
        float dt = Time.deltaTime;

        // Esc gibt die Maus frei, Linksklick fängt sie wieder ein.
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            SetCursorLocked(false);
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            SetCursorLocked(true);

        Vector2 mouse = Cursor.lockState == CursorLockMode.Locked ? input.LookMouse : Vector2.zero;
        Vector2 stick = input.LookStick;
        yaw += mouse.x * mouseSensitivity + stick.x * stickSensitivity * dt;
        pitch -= mouse.y * mouseSensitivity + stick.y * stickSensitivity * dt;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        pivot = Vector3.Lerp(pivot, target.position + targetOffset, 1f - Mathf.Exp(-followSmoothing * dt));

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 back = rotation * Vector3.back;

        float wanted = Mathf.Max(minDistance, BlockedDistance(back));
        // Bei Hindernis sofort heranrücken, danach langsam zurückfahren.
        currentDistance = wanted < currentDistance
            ? wanted
            : Mathf.Lerp(currentDistance, wanted, 1f - Mathf.Exp(-5f * dt));

        transform.SetPositionAndRotation(pivot + back * currentDistance, rotation);
    }

    /// <summary>Abstand bis zum ersten Hindernis zwischen Held und Kamera (der Held selbst zählt nicht).</summary>
    float BlockedDistance(Vector3 back)
    {
        float nearest = distance;
        RaycastHit[] hits = Physics.SphereCastAll(pivot, collisionRadius, back, distance, ~0, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.IsChildOf(target))
                continue;
            if (hit.distance < nearest)
                nearest = hit.distance;
        }
        return nearest;
    }

    static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
