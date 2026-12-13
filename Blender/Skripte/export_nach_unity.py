"""Exportiert die offene .blend-Datei als .fbx nach Unity.

Benutzung in Blender: Reiter "Scripting" -> Datei öffnen -> "Run Script".
Ziel: Assets/_Game/Grafik/Modelle/<Name der .blend-Datei>.fbx
Achsen und Maßstab werden so gesetzt, dass das Modell in Unity
richtig herum steht und 1 Blender-Meter = 1 Unity-Meter ist.
"""

from pathlib import Path

import bpy

ZIELORDNER = Path("Assets") / "_Game" / "Grafik" / "Modelle"


def repo_wurzel(start: Path) -> Path:
    """Sucht von der .blend-Datei aufwärts den Ordner, der 'Assets' enthält."""
    for ordner in [start, *start.parents]:
        if (ordner / "Assets").is_dir():
            return ordner
    raise RuntimeError("Kein 'Assets'-Ordner gefunden. Liegt die .blend-Datei im Repo?")


def main() -> None:
    if not bpy.data.filepath:
        raise RuntimeError("Bitte die .blend-Datei zuerst speichern.")

    blend = Path(bpy.data.filepath)
    ziel = repo_wurzel(blend.parent) / ZIELORDNER / f"{blend.stem}.fbx"
    ziel.parent.mkdir(parents=True, exist_ok=True)

    bpy.ops.export_scene.fbx(
        filepath=str(ziel),
        use_selection=False,
        object_types={"MESH", "ARMATURE", "EMPTY"},
        apply_scale_options="FBX_SCALE_UNITS",
        axis_forward="-Z",
        axis_up="Y",
        bake_space_transform=True,
        add_leaf_bones=False,
        bake_anim=True,
    )
    print(f"Exportiert: {ziel}")


main()
