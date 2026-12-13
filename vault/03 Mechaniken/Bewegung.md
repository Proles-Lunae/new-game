---
status: Prototyp
---
# Bewegung

Teil von [[Mechaniken]]

## Was macht der Spieler?
- Laufen relativ zur Kamera, Sprinten, Rollen.
- Kamera hinter dem Helden, frei drehbar.

## Warum macht das Spaß?
- Die Rolle macht kurz unverwundbar: Wer den Moment trifft, weicht jedem Angriff aus.
- Ausdauer zwingt zu Entscheidungen: rollen, sprinten oder später angreifen.

## Regeln und Zahlen
| Wert | Zahl |
|---|---|
| Gehen | 4 m/s |
| Sprinten | 6,5 m/s, 15 Ausdauer/s |
| Rolle | 4,5 m in 0,6 s, 20 Ausdauer |
| Unverwundbar | 0,05 – 0,4 s der Rolle |
| Ausdauer | 100, +35/s nach 0,8 s Pause |

Code: `Assets/_Game/Mechaniken/Bewegung/`

## Steuerung
| Aktion | Tastatur | Controller |
|---|---|---|
| Laufen | WASD | Linker Stick |
| Kamera | Maus | Rechter Stick |
| Sprinten | Shift | L3 |
| Rollen | Leertaste | B / Kreis |

## Offene Fragen
- Fühlt sich die Rolle richtig an (Länge, Tempo)?
