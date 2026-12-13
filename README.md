# New Game

3D-Roguelike mit harten Bossen, gebaut mit Unity 6 und Blender.

## Einrichten
1. Git LFS installieren, einmalig: `git lfs install`
2. Repo klonen.
3. Unity Hub → **Add** → **Add project from disk** → diesen Ordner wählen → mit Unity 6 öffnen.
4. Fragt Unity nach dem neuen Input System, mit **Yes** bestätigen.

## Ordner
| Ordner | Inhalt |
|---|---|
| `Assets/_Game/Story` | Dialoge, Texte, Lore |
| `Assets/_Game/Charaktere` | Held, Bosse, Gegner |
| `Assets/_Game/Mechaniken` | Bewegung, Kampf, Roguelike |
| `Assets/_Game/Grafik` | Modelle, Materialien, Texturen, Animationen, Effekte |
| `Assets/_Game/Sound` | Musik, Effekte |
| `Assets/_Game/Technik` | Kern-Code, Editor-Werkzeuge |
| `Assets/_Game/Szenen` | Unity-Szenen |
| `Blender/` | `.blend`-Quellen und Export-Skript |
| `vault/` | Obsidian-Vault mit Planung |

## Blender → Unity
`.blend` in `Blender/Quellen/` speichern → in Blender `Blender/Skripte/export_nach_unity.py` ausführen → `.fbx` landet in `Assets/_Game/Grafik/Modelle/`.
