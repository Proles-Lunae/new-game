# Technik

Zurück zur [[Startseite]]

## Leitfragen
- Welche Engine oder welches Framework (z. B. Godot, Unity, Phaser, eigenes)?
- Welche Programmiersprache?
- Für welche Plattformen (PC, Web, Handy, Konsole)?
- Wie ist der Code-Ordner aufgebaut?
- Wie wird getestet und gebaut?

## Ordner
- `Assets/_Game/` – Unity-Inhalte nach Oberbegriff
- `Blender/Quellen/` – `.blend`-Dateien
- `Blender/Skripte/` – Export nach Unity
- `Packages/manifest.json` – Unity-Pakete

## Entscheidungen
| Datum | Entscheidung | Begründung |
|---|---|---|
| 2026-12-13 | Unity 6 als Engine | 3D, gute Werkzeuge für Kampf und Animation |
| 2026-12-13 | Blender für Modelle | Kostenlos, Export per Skript nach Unity |
| 2026-12-13 | Ordner nach Oberbegriffen | Gleiche Struktur in Vault und `Assets/_Game/` |
| 2026-12-13 | Git LFS für Binärdateien | Repo bleibt klein |

## Verwandt
- [[Mechaniken]]
- [[Entwicklungsregeln]]
