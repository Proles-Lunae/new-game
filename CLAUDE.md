# Entwicklungsregeln

Quelle: `vault/07 Entwicklungsregeln/Entwicklungsregeln.md`. Bei Änderungen beide Dateien gleich halten.

## Antworten
- Jede Änderung kurz erklären: was wurde gemacht und wie.
- Alles nach Oberbegriffen sortieren: Story, Charaktere, Mechaniken, Grafik, Sound, Technik.
- Kurz antworten, nur das Nötigste.
- Sprache: Deutsch.

## Projekt
- Spiel: 3D-Roguelike mit harten Bossen. Der Held wird mit jedem Versuch stärker und folgt einer Story.
- Engine: Unity 6, C#, Input System. Modelle kommen aus Blender.
- Unity-Dateien gehören nach `Assets/_Game/<Oberbegriff>/`.
- Blender-Quellen (`.blend`) liegen in `Blender/Quellen/`. Exportiert wird mit `Blender/Skripte/export_nach_unity.py`.

## Code
- Klassen und Methoden auf Englisch, Kommentare und Texte im Spiel auf Deutsch.
- Ein Skript pro Aufgabe, im Ordner seines Oberbegriffs.

## Git
- Commit-Nachrichten auf Deutsch.
- Binärdateien (Modelle, Texturen, Audio) laufen über Git LFS.

## Tabu
- Kein Nachbau eines bestehenden Spiels (Namen, Figuren, Grafik, Musik).
