using UnityEngine;

/// <summary>
/// Ausdauer: Rollen und Sprinten verbrauchen sie, nach einer kurzen Pause lädt sie sich wieder auf.
/// Eine Aktion geht, solange noch etwas Ausdauer übrig ist (auch wenn sie nicht ganz reicht).
/// </summary>
public class Stamina : MonoBehaviour
{
    [Tooltip("Maximale Ausdauer.")]
    public float max = 100f;
    [Tooltip("Aufladung pro Sekunde.")]
    public float regenPerSecond = 35f;
    [Tooltip("Pause in Sekunden nach einer Aktion, bevor die Aufladung beginnt.")]
    public float regenDelay = 0.8f;

    public float Current { get; private set; }
    public float Normalized => max > 0f ? Current / max : 0f;

    float delayTimer;

    void Awake()
    {
        Current = max;
    }

    void Update()
    {
        if (delayTimer > 0f)
        {
            delayTimer -= Time.deltaTime;
            return;
        }
        Current = Mathf.Min(max, Current + regenPerSecond * Time.deltaTime);
    }

    /// <summary>Für einmalige Aktionen (Rolle, Angriff). Gibt false zurück, wenn die Ausdauer leer ist.</summary>
    public bool TryConsume(float amount)
    {
        if (Current <= 0f)
            return false;
        Current = Mathf.Max(0f, Current - amount);
        delayTimer = regenDelay;
        return true;
    }

    /// <summary>Für Dauer-Aktionen (Sprinten), jeden Frame aufrufen.</summary>
    public void Drain(float amount)
    {
        Current = Mathf.Max(0f, Current - amount);
        delayTimer = Mathf.Max(delayTimer, regenDelay * 0.5f);
    }
}
