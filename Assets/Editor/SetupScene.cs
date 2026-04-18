using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using System;
using System.Linq;

public class SetupScene
{
    public static void Execute()
    {
        // --- TAG "Ball" ---
        AddTag("Ball");

        // --- FOLDERS ---
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets", "Materials");

        // --- PHYSICS MATERIALS ---
        var ballPhysMat = new PhysicsMaterial2D("BallBounce") { bounciness = 0.6f, friction = 0.4f };
        AssetDatabase.CreateAsset(ballPhysMat, "Assets/Materials/BallBounce.asset");
        var rimPhysMat = new PhysicsMaterial2D("RimBounce") { bounciness = 0.5f, friction = 0.3f };
        AssetDatabase.CreateAsset(rimPhysMat, "Assets/Materials/RimBounce.asset");

        // --- SPRITES ---
        Sprite circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        Sprite square = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        // --- BALL PREFAB ---
        var ballGO = new GameObject("Ball");
        var ballSR = ballGO.AddComponent<SpriteRenderer>();
        ballSR.sprite = circle;
        ballSR.color = new Color(0.9f, 0.45f, 0.1f);
        ballGO.transform.localScale = Vector3.one * 0.5f;
        var ballRB = ballGO.AddComponent<Rigidbody2D>();
        ballRB.gravityScale = 1f;
        ballRB.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var ballCol = ballGO.AddComponent<CircleCollider2D>();
        ballCol.sharedMaterial = ballPhysMat;
        ballGO.tag = "Ball";

        var ballPrefab = PrefabUtility.SaveAsPrefabAsset(ballGO, "Assets/Prefabs/Ball.prefab");
        UnityEngine.Object.DestroyImmediate(ballGO);

        // --- CAMERA ---
        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.orthographicSize = 6f;
            cam.backgroundColor = new Color(0.12f, 0.12f, 0.22f);
        }

        // === HOOP ===
        var hoop = new GameObject("Hoop");
        hoop.transform.position = new Vector3(5f, 2.5f, 0f);

        var backboard = CreateChild(hoop, "Backboard", new Vector3(0.85f, 0.3f, 0f), new Vector3(0.25f, 1.8f, 1f));
        var bbSR = backboard.AddComponent<SpriteRenderer>();
        bbSR.sprite = square; bbSR.color = new Color(0.9f, 0.9f, 0.95f); bbSR.sortingOrder = 1;
        backboard.AddComponent<BoxCollider2D>();

        var rimL = CreateChild(hoop, "RimLeft", new Vector3(-0.3f, 0f, 0f), new Vector3(0.1f, 0.1f, 1f));
        var rlSR = rimL.AddComponent<SpriteRenderer>();
        rlSR.sprite = circle; rlSR.color = new Color(0.9f, 0.15f, 0.05f); rlSR.sortingOrder = 2;
        var rlCol = rimL.AddComponent<CircleCollider2D>();
        rlCol.sharedMaterial = rimPhysMat;

        var rimR = CreateChild(hoop, "RimRight", new Vector3(0.65f, 0f, 0f), new Vector3(0.1f, 0.1f, 1f));
        var rrSR = rimR.AddComponent<SpriteRenderer>();
        rrSR.sprite = circle; rrSR.color = new Color(0.9f, 0.15f, 0.05f); rrSR.sortingOrder = 2;
        var rrCol = rimR.AddComponent<CircleCollider2D>();
        rrCol.sharedMaterial = rimPhysMat;

        var szGO = CreateChild(hoop, "ScoreZone", new Vector3(0.175f, -0.15f, 0f), new Vector3(0.8f, 0.25f, 1f));
        var szCol = szGO.AddComponent<BoxCollider2D>();
        szCol.isTrigger = true;
        Type szType = Type.GetType("ScoreZone, Assembly-CSharp");
        if (szType != null) szGO.AddComponent(szType);

        var net = CreateChild(hoop, "Net", new Vector3(0.175f, -0.55f, 0f), new Vector3(0.6f, 0.7f, 1f));
        var netSR = net.AddComponent<SpriteRenderer>();
        netSR.sprite = square; netSR.color = new Color(1f, 1f, 1f, 0.35f); netSR.sortingOrder = 0;

        // === BALL SPAWN POINT ===
        var spawnPt = new GameObject("BallSpawnPoint");
        spawnPt.transform.position = new Vector3(-6f, -3f, 0f);

        var aimObj = new GameObject("AimLine");
        aimObj.transform.SetParent(spawnPt.transform);
        aimObj.transform.localPosition = Vector3.zero;
        var lr = aimObj.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth = 0.07f;
        lr.endWidth = 0.02f;
        var lrShader = Shader.Find("Sprites/Default");
        if (lrShader != null) lr.material = new Material(lrShader);
        lr.startColor = Color.yellow;
        lr.endColor = new Color(1f, 1f, 0f, 0.2f);
        lr.useWorldSpace = true;
        lr.sortingOrder = 10;

        Type blType = Type.GetType("BallLauncher, Assembly-CSharp");
        if (blType != null)
        {
            var blComp = spawnPt.AddComponent(blType);
            var blSO = new SerializedObject(blComp);
            blSO.FindProperty("ballPrefab").objectReferenceValue = ballPrefab;
            blSO.FindProperty("aimLine").objectReferenceValue = lr;
            blSO.ApplyModifiedProperties();
        }

        // === GAME MANAGER ===
        var gmObj = new GameObject("GameManager");
        Type gmType = Type.GetType("GameManager, Assembly-CSharp");
        Component gmComp = null;
        if (gmType != null) gmComp = gmObj.AddComponent(gmType);

        // === CANVAS + UI ===
        var canvasObj = new GameObject("Canvas");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // TMP type via reflection
        Type tmpType = FindType("TMPro.TextMeshProUGUI");

        // Score Text
        var scoreObj = CreateUIText(canvasObj.transform, "ScoreText", tmpType,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(30, -20), new Vector2(300, 60),
            "Puntos: 0", 36f, Color.white);

        // Angle Text
        var angleObj = CreateUIText(canvasObj.transform, "AngleText", tmpType,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(30, -80), new Vector2(300, 50),
            "Ángulo: 45°", 28f, Color.white);

        // Power Bar Background
        var pbBG = new GameObject("PowerBarBG");
        pbBG.transform.SetParent(canvasObj.transform, false);
        var pbBGRT = pbBG.AddComponent<RectTransform>();
        pbBGRT.anchorMin = new Vector2(0, 0);
        pbBGRT.anchorMax = new Vector2(0, 0);
        pbBGRT.pivot = new Vector2(0, 0);
        pbBGRT.anchoredPosition = new Vector2(30, 30);
        pbBGRT.sizeDelta = new Vector2(300, 35);
        var pbBGImg = pbBG.AddComponent<Image>();
        pbBGImg.color = new Color(0.15f, 0.15f, 0.15f, 0.85f);

        // Power Bar Fill
        var pbFill = new GameObject("PowerBarFill");
        pbFill.transform.SetParent(pbBG.transform, false);
        var pbFillRT = pbFill.AddComponent<RectTransform>();
        pbFillRT.anchorMin = Vector2.zero;
        pbFillRT.anchorMax = Vector2.one;
        pbFillRT.offsetMin = new Vector2(2, 2);
        pbFillRT.offsetMax = new Vector2(-2, -2);
        var pbFillImg = pbFill.AddComponent<Image>();
        pbFillImg.color = new Color(0.1f, 0.85f, 0.2f);
        pbFillImg.type = Image.Type.Filled;
        pbFillImg.fillMethod = Image.FillMethod.Horizontal;
        pbFillImg.fillAmount = 0f;

        // Power Label
        CreateUIText(pbBG.transform, "PowerLabel", tmpType,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero,
            "POTENCIA", 18f, Color.white, true);

        // Instructions
        CreateUIText(canvasObj.transform, "Instructions", tmpType,
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-20, 20), new Vector2(380, 90),
            "W/S - Ajustar ángulo\nESPACIO - Cargar potencia\nSoltar para lanzar",
            18f, new Color(1f, 1f, 1f, 0.6f));

        // Wire GameManager UI references
        if (gmComp != null && tmpType != null)
        {
            var gmSO = new SerializedObject(gmComp);
            var scoreTMPComp = scoreObj != null ? scoreObj.GetComponent(tmpType) : null;
            var angleTMPComp = angleObj != null ? angleObj.GetComponent(tmpType) : null;

            var sp1 = gmSO.FindProperty("scoreText");
            if (sp1 != null && scoreTMPComp != null) sp1.objectReferenceValue = scoreTMPComp;
            var sp2 = gmSO.FindProperty("angleText");
            if (sp2 != null && angleTMPComp != null) sp2.objectReferenceValue = angleTMPComp;
            var sp3 = gmSO.FindProperty("powerBarFill");
            if (sp3 != null) sp3.objectReferenceValue = pbFillImg;
            gmSO.ApplyModifiedProperties();
        }

        // === GROUND ===
        var ground = new GameObject("Ground");
        ground.transform.position = new Vector3(0f, -5.2f, 0f);
        ground.transform.localScale = new Vector3(25f, 1f, 1f);
        var gndSR = ground.AddComponent<SpriteRenderer>();
        gndSR.sprite = square;
        gndSR.color = new Color(0.35f, 0.22f, 0.12f);
        gndSR.sortingOrder = -1;
        ground.AddComponent<BoxCollider2D>();

        // === EVENT SYSTEM ===
        if (UnityEngine.Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        // === SAVE ===
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Basketball scene setup complete!");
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

    static GameObject CreateChild(GameObject parent, string name, Vector3 localPos, Vector3 localScale)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent.transform);
        obj.transform.localPosition = localPos;
        obj.transform.localScale = localScale;
        return obj;
    }

    static GameObject CreateUIText(Transform parent, string name, Type tmpType,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 anchoredPos, Vector2 sizeDelta,
        string text, float fontSize, Color color, bool stretch = false)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        if (stretch)
        {
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
        else
        {
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
        }

        if (tmpType != null)
        {
            var comp = obj.AddComponent(tmpType);
            var textProp = tmpType.GetProperty("text");
            if (textProp != null) textProp.SetValue(comp, text);
            var sizeProp = tmpType.GetProperty("fontSize");
            if (sizeProp != null) sizeProp.SetValue(comp, fontSize);
            var colorProp = tmpType.GetProperty("color");
            if (colorProp != null) colorProp.SetValue(comp, color);
        }
        return obj;
    }

    static void AddTag(string tag)
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0) return;
        var so = new SerializedObject(assets[0]);
        var tags = so.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        so.ApplyModifiedProperties();
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }
}
