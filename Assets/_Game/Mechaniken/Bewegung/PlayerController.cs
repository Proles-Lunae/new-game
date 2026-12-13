using UnityEngine;

/// <summary>
/// Bewegung des Helden: Laufen relativ zur Kamera, Sprinten, Rollen mit Unverwundbarkeit, Schwerkraft.
/// </summary>
[RequireComponent(typeof(CharacterController), typeof(PlayerInputReader), typeof(Stamina))]
public class PlayerController : MonoBehaviour
{
    [Header("Laufen")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 6.5f;
    [Tooltip("Wie schnell die Geschwindigkeit erreicht wird (m/s²).")]
    public float acceleration = 25f;
    [Tooltip("Drehgeschwindigkeit in Grad pro Sekunde.")]
    public float turnSpeed = 720f;

    [Header("Sprinten")]
    public float sprintStaminaPerSecond = 15f;

    [Header("Rollen")]
    public float rollDistance = 4.5f;
    public float rollDuration = 0.6f;
    [Tooltip("Unverwundbar zwischen diesen Zeitpunkten der Rolle (Sekunden).")]
    public Vector2 invulnerableWindow = new Vector2(0.05f, 0.4f);
    public float rollStaminaCost = 20f;
    [Tooltip("Pause nach der Rolle, bevor man wieder handeln kann.")]
    public float rollRecovery = 0.15f;
    [Tooltip("Ein Rollen-Tastendruck wird so lange gemerkt, falls er etwas zu früh kommt.")]
    public float rollInputBuffer = 0.2f;

    [Header("Schwerkraft")]
    public float gravity = -25f;

    public bool IsRolling { get; private set; }
    public bool IsInvulnerable { get; private set; }
    public bool IsSprinting { get; private set; }

    CharacterController controller;
    PlayerInputReader input;
    Stamina stamina;
    Transform cameraTransform;

    Vector3 planarVelocity;
    float verticalVelocity;
    Vector3 rollDirection;
    float rollTime;
    float recoveryTimer;
    float rollBufferTimer;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        input = GetComponent<PlayerInputReader>();
        stamina = GetComponent<Stamina>();
    }

    void Start()
    {
        if (Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        Vector3 wishDirection = CameraRelative(input.Move);

        if (input.RollPressed)
            rollBufferTimer = rollInputBuffer;
        else
            rollBufferTimer -= dt;

        if (IsRolling)
        {
            UpdateRoll(dt);
        }
        else
        {
            recoveryTimer -= dt;
            bool canAct = recoveryTimer <= 0f && controller.isGrounded;
            if (canAct && rollBufferTimer > 0f && stamina.TryConsume(rollStaminaCost))
                StartRoll(wishDirection);
            else
                UpdateMove(wishDirection, dt);
        }

        // Schwerkraft: am Boden leicht nach unten drücken, damit isGrounded stabil bleibt.
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        verticalVelocity += gravity * dt;

        Vector3 velocity = planarVelocity;
        velocity.y = verticalVelocity;
        controller.Move(velocity * dt);
    }

    void UpdateMove(Vector3 wishDirection, float dt)
    {
        bool hasInput = wishDirection.sqrMagnitude > 0.01f;
        IsSprinting = hasInput && input.SprintHeld && stamina.Current > 0f;

        float speed = IsSprinting ? sprintSpeed : walkSpeed;
        Vector3 targetVelocity = wishDirection * speed;
        planarVelocity = Vector3.MoveTowards(planarVelocity, targetVelocity, acceleration * dt);

        if (IsSprinting)
            stamina.Drain(sprintStaminaPerSecond * dt);

        if (hasInput)
            FaceDirection(wishDirection, turnSpeed * dt);
    }

    void StartRoll(Vector3 wishDirection)
    {
        rollBufferTimer = 0f;
        IsRolling = true;
        IsSprinting = false;
        rollTime = 0f;
        // Ohne Eingabe rollt man nach vorne.
        rollDirection = wishDirection.sqrMagnitude > 0.01f ? wishDirection.normalized : transform.forward;
        FaceDirection(rollDirection, 360f);
    }

    void UpdateRoll(float dt)
    {
        rollTime += dt;
        float t = Mathf.Clamp01(rollTime / rollDuration);

        // Schnell starten, langsam auslaufen. Die Fläche unter 2*(1-t) ist 1, also legt man genau rollDistance zurück.
        float speed = rollDistance / rollDuration * 2f * (1f - t);
        planarVelocity = rollDirection * speed;

        IsInvulnerable = rollTime >= invulnerableWindow.x && rollTime <= invulnerableWindow.y;

        if (rollTime >= rollDuration)
        {
            IsRolling = false;
            IsInvulnerable = false;
            recoveryTimer = rollRecovery;
            planarVelocity = Vector3.zero;
        }
    }

    void FaceDirection(Vector3 direction, float maxDegrees)
    {
        Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, maxDegrees);
    }

    /// <summary>Wandelt die Stick-/WASD-Eingabe in eine Richtung relativ zur Kamera um.</summary>
    Vector3 CameraRelative(Vector2 move)
    {
        Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        Vector3 direction = forward * move.y + right * move.x;
        return Vector3.ClampMagnitude(direction, 1f);
    }
}
