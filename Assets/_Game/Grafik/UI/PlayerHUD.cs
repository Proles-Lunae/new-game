using UnityEngine;

/// <summary>
/// Einfache Anzeige für den Prototyp: Ausdauerbalken und Steuerungshilfe.
/// Wird später durch ein richtiges UI ersetzt.
/// </summary>
public class PlayerHUD : MonoBehaviour
{
    public Stamina stamina;
    public PlayerController player;

    static readonly Color Background = new Color(0f, 0f, 0f, 0.6f);
    static readonly Color StaminaColor = new Color(0.35f, 0.75f, 0.3f);
    static readonly Color InvulnerableColor = new Color(1f, 1f, 1f, 0.9f);

    void OnGUI()
    {
        if (stamina == null)
            return;

        Rect bar = new Rect(20, 20, 300, 14);
        DrawRect(bar, Background);
        Rect fill = new Rect(bar.x + 2, bar.y + 2, (bar.width - 4) * stamina.Normalized, bar.height - 4);
        DrawRect(fill, StaminaColor);

        // Weißer Punkt, solange die Rolle unverwundbar macht – hilft beim Einstellen.
        if (player != null && player.IsInvulnerable)
            DrawRect(new Rect(bar.xMax + 8, bar.y, 14, 14), InvulnerableColor);

        GUI.Label(new Rect(20, 40, 600, 22),
            "WASD/Linker Stick: Laufen   Shift/L3: Sprinten   Leertaste/B: Rollen   Esc: Maus freigeben");
    }

    static void DrawRect(Rect rect, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = old;
    }
}
