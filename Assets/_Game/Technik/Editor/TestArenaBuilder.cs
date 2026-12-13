using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Menü "New Game → Testarena erstellen": baut eine Testszene mit Boden, Säulen, Rampe,
/// Held und Kamera, damit Bewegung und Kamera sofort ausprobiert werden können.
/// </summary>
public static class TestArenaBuilder
{
    const string ScenePath = "Assets/_Game/Szenen/TestArena.unity";
    const string MaterialFolder = "Assets/_Game/Grafik/Materialien";

    [MenuItem("New Game/Testarena erstellen")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        // Neue Szene mit Kamera und Sonnenlicht.
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Material groundMat = GetMaterial("Boden", new Color(0.22f, 0.22f, 0.25f));
        Material stoneMat = GetMaterial("Stein", new Color(0.45f, 0.43f, 0.4f));
        Material heroMat = GetMaterial("Held", new Color(0.7f, 0.15f, 0.15f));

        // Boden: 60 x 60 Meter.
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Boden";
        ground.transform.localScale = new Vector3(6f, 1f, 6f);
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        // Säulen im Kreis – zum Testen der Kamera-Kollision.
        var pillars = new GameObject("Säulen");
        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI * 2f / 8f;
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.name = $"Säule {i + 1}";
            pillar.transform.SetParent(pillars.transform);
            pillar.transform.position = new Vector3(Mathf.Cos(angle) * 14f, 2.5f, Mathf.Sin(angle) * 14f);
            pillar.transform.localScale = new Vector3(1.5f, 5f, 1.5f);
            pillar.GetComponent<Renderer>().sharedMaterial = stoneMat;
        }

        // Rampe – zum Testen von Steigungen.
        var ramp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ramp.name = "Rampe";
        ramp.transform.position = new Vector3(6f, 0.9f, 6f);
        ramp.transform.rotation = Quaternion.Euler(-15f, 0f, 0f);
        ramp.transform.localScale = new Vector3(3f, 0.3f, 7f);
        ramp.GetComponent<Renderer>().sharedMaterial = stoneMat;

        // Held: leeres Objekt mit CharacterController, Kapsel als Körper, kleiner Würfel als "Nase" für die Blickrichtung.
        var hero = new GameObject("Held");
        hero.transform.position = new Vector3(0f, 0.1f, 0f);
        var cc = hero.AddComponent<CharacterController>();
        cc.center = new Vector3(0f, 1f, 0f);
        cc.height = 2f;
        cc.radius = 0.4f;

        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Körper";
        Object.DestroyImmediate(body.GetComponent<Collider>());
        body.transform.SetParent(hero.transform, false);
        body.transform.localPosition = new Vector3(0f, 1f, 0f);
        body.GetComponent<Renderer>().sharedMaterial = heroMat;

        var nose = GameObject.CreatePrimitive(PrimitiveType.Cube);
        nose.name = "Blickrichtung";
        Object.DestroyImmediate(nose.GetComponent<Collider>());
        nose.transform.SetParent(hero.transform, false);
        nose.transform.localPosition = new Vector3(0f, 1.5f, 0.45f);
        nose.transform.localScale = new Vector3(0.2f, 0.2f, 0.3f);
        nose.GetComponent<Renderer>().sharedMaterial = stoneMat;

        var controller = hero.AddComponent<PlayerController>(); // fügt InputReader und Stamina automatisch hinzu
        var reader = hero.GetComponent<PlayerInputReader>();
        var stamina = hero.GetComponent<Stamina>();
        var hud = hero.AddComponent<PlayerHUD>();
        hud.stamina = stamina;
        hud.player = controller;

        // Kamera.
        var camObject = GameObject.FindWithTag("MainCamera");
        var thirdPerson = camObject.AddComponent<ThirdPersonCamera>();
        thirdPerson.target = hero.transform;
        thirdPerson.input = reader;
        camObject.transform.position = new Vector3(0f, 3f, -5f);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuildSettings(ScenePath);
        Debug.Log($"Testarena erstellt: {ScenePath}. Auf Play drücken zum Testen.");
    }

    /// <summary>Lädt ein Material oder legt es an. Nimmt den passenden Shader zur aktiven Render-Pipeline.</summary>
    static Material GetMaterial(string name, Color color)
    {
        string path = $"{MaterialFolder}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = GraphicsSettings.currentRenderPipeline != null
                ? GraphicsSettings.currentRenderPipeline.defaultMaterial.shader
                : Shader.Find("Standard");
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }

    static void AddToBuildSettings(string path)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (scenes.Exists(s => s.path == path))
            return;
        scenes.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
