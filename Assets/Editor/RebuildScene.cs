using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using System;
using System.IO;

public class RebuildScene
{
    public static void Execute()
    {
        // --- Generate sprite textures ---
        EnsureFolder("Assets", "Sprites");

        Sprite circleSprite = CreateCircleSprite("Ball_Circle", 256, Color.white);
        Sprite squareSprite = CreateSquareSprite("White_Square", 64, Color.white);

        // --- Delete all old objects except Camera and Light ---
        var allRoots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var go in allRoots)
        {
            if (go.name != "Main Camera" && go.name != "Global Light 2D")
                UnityEngine.Object.DestroyImmediate(go);
        }

        // --- Camera ---
        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.orthographicSize = 6f;
            cam.backgroundColor = new Color(0.05f, 0.05f, 0.12f);
        }

        // ==========  BACKGROUND ==========
        var bg = MakeSprite("Background", squareSprite, new Color(0.15f, 0.28f, 0.52f),
            new Vector3(0f, 1.5f, 0f), new Vector3(25f, 16f, 1f), -10);

        var courtFloor = MakeSprite("CourtFloor", squareSprite, new Color(0.76f, 0.55f, 0.32f),
            new Vector3(0f, -3f, 0f), new Vector3(25f, 6f, 1f), -9);

        // Court lines
        MakeSprite("CourtLine1", squareSprite, new Color(1f, 1f, 1f, 0.5f),
            new Vector3(0f, -0.02f, 0f), new Vector3(25f, 0.04f, 1f), -8);
        MakeSprite("FreeThrowLine", squareSprite, new Color(1f, 1f, 1f, 0.3f),
            new Vector3(-2f, -2f, 0f), new Vector3(0.04f, 4f, 1f), -8);

        // ==========  GROUND (physics) ==========
        var ground = MakeSprite("Ground", squareSprite, new Color(0.28f, 0.18f, 0.08f),
            new Vector3(0f, -6.2f, 0f), new Vector3(25f, 0.5f, 1f), -7);
        ground.AddComponent<BoxCollider2D>();

        // Walls
        var wallLeft = new GameObject("WallLeft");
        wallLeft.transform.position = new Vector3(-12f, 0f, 0f);
        wallLeft.transform.localScale = new Vector3(0.5f, 20f, 1f);
        wallLeft.AddComponent<BoxCollider2D>();

        var wallRight = new GameObject("WallRight");
        wallRight.transform.position = new Vector3(12f, 0f, 0f);
        wallRight.transform.localScale = new Vector3(0.5f, 20f, 1f);
        wallRight.AddComponent<BoxCollider2D>();

        // ==========  HOOP POLE ==========
        MakeSprite("HoopPole", squareSprite, new Color(0.55f, 0.55f, 0.6f),
            new Vector3(6.3f, -1f, 0f), new Vector3(0.15f, 6f, 1f), -5);

        // Pole horizontal arm
        MakeSprite("HoopArm", squareSprite, new Color(0.55f, 0.55f, 0.6f),
            new Vector3(5.45f, 2.8f, 0f), new Vector3(1.8f, 0.1f, 1f), -5);

        // ==========  HOOP ==========
        var hoop = new GameObject("Hoop");
        hoop.transform.position = new Vector3(4.8f, 2.5f, 0f);

        // Backboard
        var backboard = CreateChild(hoop, "Backboard",
            new Vector3(0.95f, 0.2f, 0f), new Vector3(0.2f, 1.6f, 1f));
        var bbSR = backboard.AddComponent<SpriteRenderer>();
        bbSR.sprite = squareSprite; bbSR.color = new Color(1f, 1f, 1f, 0.9f); bbSR.sortingOrder = 2;
        backboard.AddComponent<BoxCollider2D>();

        // Rim Left
        var rimL = CreateChild(hoop, "RimLeft",
            new Vector3(-0.35f, -0.05f, 0f), new Vector3(0.12f, 0.12f, 1f));
        var rlSR = rimL.AddComponent<SpriteRenderer>();
        rlSR.sprite = circleSprite; rlSR.color = new Color(0.9f, 0.25f, 0.1f); rlSR.sortingOrder = 3;
        var rlCol = rimL.AddComponent<CircleCollider2D>();
        rlCol.sharedMaterial = GetOrCreatePhysMat("Assets/Materials/RimBounce.asset", 0.5f, 0.3f);

        // Rim Right
        var rimR = CreateChild(hoop, "RimRight",
            new Vector3(0.7f, -0.05f, 0f), new Vector3(0.12f, 0.12f, 1f));
        var rrSR = rimR.AddComponent<SpriteRenderer>();
        rrSR.sprite = circleSprite; rrSR.color = new Color(0.9f, 0.25f, 0.1f); rrSR.sortingOrder = 3;
        var rrCol = rimR.AddComponent<CircleCollider2D>();
        rrCol.sharedMaterial = GetOrCreatePhysMat("Assets/Materials/RimBounce.asset", 0.5f, 0.3f);

        // Rim bar (visual connection between rim dots)
        var rimBar = CreateChild(hoop, "RimBar",
            new Vector3(0.175f, -0.05f, 0f), new Vector3(0.92f, 0.05f, 1f));
        var rbSR = rimBar.AddComponent<SpriteRenderer>();
        rbSR.sprite = squareSprite; rbSR.color = new Color(0.9f, 0.25f, 0.1f); rbSR.sortingOrder = 2;

        // Score Zone (trigger)
        var szGO = CreateChild(hoop, "ScoreZone",
            new Vector3(0.175f, -0.2f, 0f), new Vector3(0.7f, 0.15f, 1f));
        var szCol = szGO.AddComponent<BoxCollider2D>();
        szCol.isTrigger = true;
        Type szType = Type.GetType("ScoreZone, Assembly-CSharp");
        if (szType != null) szGO.AddComponent(szType);

        // Net (decorative lines)
        var net = CreateChild(hoop, "Net",
            new Vector3(0.175f, -0.65f, 0f), new Vector3(0.55f, 0.7f, 1f));
        var netSR = net.AddComponent<SpriteRenderer>();
        netSR.sprite = squareSprite; netSR.color = new Color(1f, 1f, 1f, 0.2f); netSR.sortingOrder = 1;

        // ==========  BALL PREFAB ==========
        EnsureFolder("Assets", "Prefabs");
        if (File.Exists(Application.dataPath + "/Prefabs/Ball.prefab"))
            AssetDatabase.DeleteAsset("Assets/Prefabs/Ball.prefab");

        var ballGO = new GameObject("Ball");
        var ballSR = ballGO.AddComponent<SpriteRenderer>();
        ballSR.sprite = circleSprite;
        ballSR.color = new Color(0.92f, 0.55f, 0.13f);
        ballSR.sortingOrder = 5;
        ballGO.transform.localScale = Vector3.one * 0.55f;
        var ballRB = ballGO.AddComponent<Rigidbody2D>();
        ballRB.gravityScale = 1.5f;
        ballRB.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        ballRB.mass = 0.6f;
        var ballCol = ballGO.AddComponent<CircleCollider2D>();
        ballCol.sharedMaterial = GetOrCreatePhysMat("Assets/Materials/BallBounce.asset", 0.6f, 0.4f);
        ballGO.tag = "Ball";

        var ballPrefab = PrefabUtility.SaveAsPrefabAsset(ballGO, "Assets/Prefabs/Ball.prefab");
        UnityEngine.Object.DestroyImmediate(ballGO);

        // ==========  BALL SPAWN + LAUNCHER ==========
        var spawnPt = new GameObject("BallSpawnPoint");
        spawnPt.transform.position = new Vector3(-5.5f, -3.5f, 0f);

        // Aim arrow indicator
        var aimObj = new GameObject("AimLine");
        aimObj.transform.SetParent(spawnPt.transform);
        aimObj.transform.localPosition = Vector3.zero;
        var lr = aimObj.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth = 0.1f;
        lr.endWidth = 0.03f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = new Color(1f, 1f, 0f, 0.9f);
        lr.endColor = new Color(1f, 1f, 0f, 0.15f);
        lr.useWorldSpace = true;
        lr.sortingOrder = 10;

        Type blType = Type.GetType("BallLauncher, Assembly-CSharp");
        if (blType != null)
        {
            var blComp = spawnPt.AddComponent(blType);
            var blSO = new SerializedObject(blComp);
            blSO.FindProperty("ballPrefab").objectReferenceValue = ballPrefab;
            blSO.FindProperty("aimLine").objectReferenceValue = lr;
            blSO.FindProperty("aimLineLength").floatValue = 2.5f;
            blSO.ApplyModifiedProperties();
        }

        // ==========  GAME MANAGER ==========
        var gmObj = new GameObject("GameManager");
        Type gmType = Type.GetType("GameManager, Assembly-CSharp");
        Component gmComp = null;
        if (gmType != null) gmComp = gmObj.AddComponent(gmType);

        // ==========  UI CANVAS ==========
        var canvasObj = new GameObject("Canvas");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        Type tmpType = FindType("TMPro.TextMeshProUGUI");

        var scoreObj = MakeUIText(canvasObj.transform, "ScoreText", tmpType,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(30, -20), new Vector2(350, 65),
            "Puntos: 0", 42f, Color.white);

        var angleObj = MakeUIText(canvasObj.transform, "AngleText", tmpType,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(30, -80), new Vector2(350, 50),
            "Ángulo: 45°", 30f, new Color(1f, 1f, 0.7f));

        // Power Bar Background
        var pbBG = new GameObject("PowerBarBG");
        pbBG.transform.SetParent(canvasObj.transform, false);
        var pbBGRT = pbBG.AddComponent<RectTransform>();
        pbBGRT.anchorMin = new Vector2(0, 0); pbBGRT.anchorMax = new Vector2(0, 0);
        pbBGRT.pivot = new Vector2(0, 0);
        pbBGRT.anchoredPosition = new Vector2(30, 30);
        pbBGRT.sizeDelta = new Vector2(320, 40);
        var pbBGImg = pbBG.AddComponent<Image>();
        pbBGImg.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);

        // Power Bar Fill
        var pbFill = new GameObject("PowerBarFill");
        pbFill.transform.SetParent(pbBG.transform, false);
        var pbFillRT = pbFill.AddComponent<RectTransform>();
        pbFillRT.anchorMin = Vector2.zero; pbFillRT.anchorMax = Vector2.one;
        pbFillRT.offsetMin = new Vector2(3, 3); pbFillRT.offsetMax = new Vector2(-3, -3);
        var pbFillImg = pbFill.AddComponent<Image>();
        pbFillImg.color = new Color(0.15f, 0.9f, 0.25f);
        pbFillImg.type = Image.Type.Filled;
        pbFillImg.fillMethod = Image.FillMethod.Horizontal;
        pbFillImg.fillAmount = 0f;

        // Power Label
        MakeUIText(pbBG.transform, "PowerLabel", tmpType,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero,
            "POTENCIA", 20f, Color.white, true);

        // Instructions
        MakeUIText(canvasObj.transform, "Instructions", tmpType,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-20, 30), new Vector2(350, 100),
            "W / S  -  Ajustar ángulo\nESPACIO mantener  -  Cargar potencia\nSoltar ESPACIO  -  Lanzar",
            20f, new Color(1f, 1f, 1f, 0.55f));

        // Wire GM references
        if (gmComp != null && tmpType != null)
        {
            var gmSO = new SerializedObject(gmComp);
            var sc = scoreObj != null ? scoreObj.GetComponent(tmpType) : null;
            var an = angleObj != null ? angleObj.GetComponent(tmpType) : null;
            if (sc != null) gmSO.FindProperty("scoreText").objectReferenceValue = sc;
            if (an != null) gmSO.FindProperty("angleText").objectReferenceValue = an;
            gmSO.FindProperty("powerBarFill").objectReferenceValue = pbFillImg;
            gmSO.ApplyModifiedProperties();
        }

        // Event System
        if (UnityEngine.Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Scene rebuilt successfully!");
    }

    // --- HELPERS ---

    static Sprite CreateCircleSprite(string name, int size, Color color)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = size / 2f;
        float radius = size / 2f - 1f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                if (dist <= radius)
                    tex.SetPixel(x, y, color);
                else if (dist <= radius + 1f)
                    tex.SetPixel(x, y, new Color(color.r, color.g, color.b, Mathf.Clamp01(radius + 1f - dist)));
                else
                    tex.SetPixel(x, y, Color.clear);
            }
        tex.Apply();
        string path = $"Assets/Sprites/{name}.png";
        File.WriteAllBytes(Application.dataPath + $"/Sprites/{name}.png", tex.EncodeToPNG());
        AssetDatabase.Refresh();

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 256;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Sprite CreateSquareSprite(string name, int size, Color color)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, color);
        tex.Apply();
        string path = $"Assets/Sprites/{name}.png";
        File.WriteAllBytes(Application.dataPath + $"/Sprites/{name}.png", tex.EncodeToPNG());
        AssetDatabase.Refresh();

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 64;
            importer.filterMode = FilterMode.Point;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static GameObject MakeSprite(string name, Sprite sprite, Color color,
        Vector3 pos, Vector3 scale, int sortOrder)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        go.transform.localScale = scale;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = sortOrder;
        return go;
    }

    static GameObject CreateChild(GameObject parent, string name, Vector3 localPos, Vector3 localScale)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent.transform);
        obj.transform.localPosition = localPos;
        obj.transform.localScale = localScale;
        return obj;
    }

    static PhysicsMaterial2D GetOrCreatePhysMat(string path, float bounce, float friction)
    {
        var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (mat != null) return mat;
        mat = new PhysicsMaterial2D(Path.GetFileNameWithoutExtension(path))
        {
            bounciness = bounce,
            friction = friction
        };
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static GameObject MakeUIText(Transform parent, string name, Type tmpType,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 anchoredPos, Vector2 sizeDelta,
        string text, float fontSize, Color color, bool stretch = false)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.pivot = pivot;
        if (stretch) { rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; }
        else { rt.anchoredPosition = anchoredPos; rt.sizeDelta = sizeDelta; }

        if (tmpType != null)
        {
            var comp = obj.AddComponent(tmpType);
            tmpType.GetProperty("text")?.SetValue(comp, text);
            tmpType.GetProperty("fontSize")?.SetValue(comp, fontSize);
            tmpType.GetProperty("color")?.SetValue(comp, color);
        }
        return obj;
    }

    static Type FindType(string fullName)
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = asm.GetType(fullName);
            if (t != null) return t;
        }
        return null;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }
}
