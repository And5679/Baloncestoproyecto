using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using System;
using System.IO;

public class RebuildSceneV3
{
    public static void Execute()
    {
        EnsureFolder("Assets", "Sprites");
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets", "Materials");

        // Generate textures
        Sprite circle = CreateCircleSprite("Circle", 256, Color.white);
        Sprite square = CreateSquareSprite("Square", 64, Color.white);
        Sprite basketballSprite = CreateBasketballSprite("Basketball", 256);
        Sprite netSprite = CreateNetSprite("Net", 128, 256);
        Sprite backboardSprite = CreateBackboardSprite("Backboard", 64, 256);

        // Clear scene
        var allRoots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var go in allRoots)
        {
            if (go.name != "Main Camera" && go.name != "Global Light 2D")
                UnityEngine.Object.DestroyImmediate(go);
        }

        // Camera — zoomed in for bigger elements
        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.orthographicSize = 4.5f;
            cam.backgroundColor = new Color(0.05f, 0.05f, 0.12f);
        }

        // ===== BACKGROUND =====
        MakeSprite("Background", square, new Color(0.12f, 0.22f, 0.48f),
            new Vector3(0f, 2f, 0f), new Vector3(20f, 12f, 1f), -10);
        MakeSprite("CourtFloor", square, new Color(0.72f, 0.50f, 0.28f),
            new Vector3(0f, -3f, 0f), new Vector3(20f, 5f, 1f), -9);
        // Court surface line
        MakeSprite("CourtLine", square, new Color(1f, 1f, 1f, 0.25f),
            new Vector3(0f, -0.5f, 0f), new Vector3(20f, 0.04f, 1f), -8);
        // Three point line
        MakeSprite("ThreePointLine", square, new Color(1f, 1f, 1f, 0.15f),
            new Vector3(-0.5f, -2f, 0f), new Vector3(0.04f, 4f, 1f), -8);
        // Floor shine
        MakeSprite("FloorShine", square, new Color(1f, 0.9f, 0.7f, 0.06f),
            new Vector3(-1.5f, -2f, 0f), new Vector3(8f, 4f, 1f), -8);

        // Ground collider
        var ground = new GameObject("Ground");
        ground.transform.position = new Vector3(0f, -5f, 0f);
        ground.transform.localScale = new Vector3(25f, 1f, 1f);
        ground.AddComponent<BoxCollider2D>();

        // Walls
        MakeWall("WallLeft", new Vector3(-9f, 0f, 0f));
        MakeWall("WallRight", new Vector3(9f, 0f, 0f));
        MakeWall("Ceiling", new Vector3(0f, 7f, 0f), true);

        // ===== HOOP STRUCTURE (BIGGER) =====
        // Pole
        MakeSprite("HoopPole", square, new Color(0.45f, 0.45f, 0.5f),
            new Vector3(5.8f, 0.5f, 0f), new Vector3(0.18f, 5f, 1f), -4);
        // Arm connecting pole to hoop
        MakeSprite("HoopArm", square, new Color(0.5f, 0.5f, 0.55f),
            new Vector3(4.65f, 2.5f, 0f), new Vector3(2.5f, 0.1f, 1f), -3);

        // Hoop parent — scaled 1.5x for visibility
        var hoop = new GameObject("Hoop");
        hoop.transform.position = new Vector3(3.5f, 1.8f, 0f);
        hoop.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

        // Backboard
        var bb = CreateChild(hoop, "Backboard", new Vector3(1.15f, 0.15f, 0f), new Vector3(0.18f, 1.4f, 1f));
        var bbSR = bb.AddComponent<SpriteRenderer>();
        bbSR.sprite = backboardSprite;
        bbSR.color = Color.white;
        bbSR.sortingOrder = 1;
        bb.AddComponent<BoxCollider2D>();

        // Backboard target square
        var bbTarget = CreateChild(hoop, "BackboardTarget", new Vector3(1.0f, -0.1f, 0f), new Vector3(0.04f, 0.4f, 1f));
        var btSR = bbTarget.AddComponent<SpriteRenderer>();
        btSR.sprite = square;
        btSR.color = new Color(0.9f, 0.15f, 0.1f, 0.7f);
        btSR.sortingOrder = 2;

        // Rim bracket
        var bracket = CreateChild(hoop, "RimBracket", new Vector3(0.7f, -0.15f, 0f), new Vector3(0.45f, 0.06f, 1f));
        var brSR = bracket.AddComponent<SpriteRenderer>();
        brSR.sprite = square;
        brSR.color = new Color(0.4f, 0.4f, 0.45f);
        brSR.sortingOrder = 3;

        // Rim bar
        var rimVis = CreateChild(hoop, "RimVisual", new Vector3(0.1f, -0.18f, 0f), new Vector3(0.9f, 0.12f, 1f));
        var rvSR = rimVis.AddComponent<SpriteRenderer>();
        rvSR.sprite = square;
        rvSR.color = new Color(0.92f, 0.35f, 0.08f);
        rvSR.sortingOrder = 4;

        // Rim ends
        var rimPhysMat = GetOrCreatePhysMat("Assets/Materials/RimBounce.asset", 0.45f, 0.35f);

        var rimL = CreateChild(hoop, "RimLeft", new Vector3(-0.35f, -0.18f, 0f), new Vector3(0.13f, 0.13f, 1f));
        var rlSR = rimL.AddComponent<SpriteRenderer>();
        rlSR.sprite = circle; rlSR.color = new Color(0.92f, 0.35f, 0.08f); rlSR.sortingOrder = 5;
        var rlCol = rimL.AddComponent<CircleCollider2D>();
        rlCol.sharedMaterial = rimPhysMat;

        var rimR = CreateChild(hoop, "RimRight", new Vector3(0.55f, -0.18f, 0f), new Vector3(0.13f, 0.13f, 1f));
        var rrSR = rimR.AddComponent<SpriteRenderer>();
        rrSR.sprite = circle; rrSR.color = new Color(0.92f, 0.35f, 0.08f); rrSR.sortingOrder = 5;
        var rrCol = rimR.AddComponent<CircleCollider2D>();
        rrCol.sharedMaterial = rimPhysMat;

        // Score Zone trigger
        var szGO = CreateChild(hoop, "ScoreZone", new Vector3(0.1f, -0.35f, 0f), new Vector3(0.6f, 0.12f, 1f));
        var szCol = szGO.AddComponent<BoxCollider2D>();
        szCol.isTrigger = true;
        Type szType = Type.GetType("ScoreZone, Assembly-CSharp");
        if (szType != null) szGO.AddComponent(szType);

        // Net
        var net = CreateChild(hoop, "Net", new Vector3(0.1f, -0.75f, 0f), new Vector3(0.7f, 0.95f, 1f));
        var netSR = net.AddComponent<SpriteRenderer>();
        netSR.sprite = netSprite;
        netSR.color = new Color(1f, 1f, 1f, 0.85f);
        netSR.sortingOrder = 0;

        // ===== BALL PREFAB (BIGGER) =====
        if (File.Exists(Application.dataPath + "/Prefabs/Ball.prefab"))
            AssetDatabase.DeleteAsset("Assets/Prefabs/Ball.prefab");

        var ballPhysMat = GetOrCreatePhysMat("Assets/Materials/BallBounce.asset", 0.55f, 0.5f);
        var ballGO = new GameObject("Ball");
        var ballSR = ballGO.AddComponent<SpriteRenderer>();
        ballSR.sprite = basketballSprite;
        ballSR.color = Color.white;
        ballSR.sortingOrder = 6;
        ballGO.transform.localScale = Vector3.one * 0.7f;
        var ballRB = ballGO.AddComponent<Rigidbody2D>();
        ballRB.gravityScale = 1.8f;
        ballRB.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        ballRB.mass = 0.5f;
        ballRB.linearDamping = 0.1f;
        ballRB.angularDamping = 0.3f;
        var ballCol = ballGO.AddComponent<CircleCollider2D>();
        ballCol.sharedMaterial = ballPhysMat;
        ballGO.tag = "Ball";

        var ballPrefab = PrefabUtility.SaveAsPrefabAsset(ballGO, "Assets/Prefabs/Ball.prefab");
        UnityEngine.Object.DestroyImmediate(ballGO);

        // ===== SPAWN POINT + LAUNCHER =====
        var spawnPt = new GameObject("BallSpawnPoint");
        spawnPt.transform.position = new Vector3(-3.5f, -2f, 0f);

        // Aim Line
        var aimObj = new GameObject("AimLine");
        aimObj.transform.SetParent(spawnPt.transform);
        aimObj.transform.localPosition = Vector3.zero;
        var lr = aimObj.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.startWidth = 0.15f; lr.endWidth = 0.04f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = new Color(1f, 1f, 0.2f, 0.9f);
        lr.endColor = new Color(1f, 1f, 0.2f, 0.1f);
        lr.useWorldSpace = true; lr.sortingOrder = 10;

        // Trajectory preview line
        var trajObj = new GameObject("TrajectoryLine");
        trajObj.transform.SetParent(spawnPt.transform);
        trajObj.transform.localPosition = Vector3.zero;
        var trajLR = trajObj.AddComponent<LineRenderer>();
        trajLR.positionCount = 0;
        trajLR.startWidth = 0.08f; trajLR.endWidth = 0.03f;
        trajLR.material = new Material(Shader.Find("Sprites/Default"));
        trajLR.startColor = new Color(1f, 1f, 1f, 0.4f);
        trajLR.endColor = new Color(1f, 1f, 1f, 0.05f);
        trajLR.useWorldSpace = true; trajLR.sortingOrder = 9;

        Type blType = Type.GetType("BallLauncher, Assembly-CSharp");
        if (blType != null)
        {
            var blComp = spawnPt.AddComponent(blType);
            var blSO = new SerializedObject(blComp);
            blSO.FindProperty("ballPrefab").objectReferenceValue = ballPrefab;
            blSO.FindProperty("aimLine").objectReferenceValue = lr;
            blSO.FindProperty("aimLineLength").floatValue = 2.0f;
            blSO.FindProperty("trajectoryLine").objectReferenceValue = trajLR;
            blSO.ApplyModifiedProperties();
        }

        // ===== CELEBRATION PARTICLES (FIREWORKS) =====
        var fireworksObj = new GameObject("CelebrationParticles");
        fireworksObj.transform.position = new Vector3(3.5f, 2f, 0f);

        var ps = fireworksObj.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.5f, 3f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 10f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.25f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.1f, 0.1f),
            new Color(1f, 0.9f, 0f));
        main.gravityModifier = 0.5f;
        main.maxParticles = 150;
        main.loop = false;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, 360f * Mathf.Deg2Rad);

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 120)
        });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.5f;
        shape.arc = 360f;

        var colorOL = ps.colorOverLifetime;
        colorOL.enabled = true;
        var fadeGrad = new Gradient();
        fadeGrad.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.white, 0f),
                new GradientColorKey(Color.white, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 0.5f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOL.color = new ParticleSystem.MinMaxGradient(fadeGrad);

        var sizeOL = ps.sizeOverLifetime;
        sizeOL.enabled = true;
        sizeOL.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0.3f));

        var rotOL = ps.rotationOverLifetime;
        rotOL.enabled = true;
        rotOL.z = new ParticleSystem.MinMaxCurve(-180f * Mathf.Deg2Rad, 180f * Mathf.Deg2Rad);

        var psr = fireworksObj.GetComponent<ParticleSystemRenderer>();
        psr.material = new Material(Shader.Find("Sprites/Default"));
        psr.sortingOrder = 50;

        // ===== GAME MANAGER =====
        var gmObj = new GameObject("GameManager");
        Type gmType = Type.GetType("GameManager, Assembly-CSharp");
        Component gmComp = null;
        if (gmType != null) gmComp = gmObj.AddComponent(gmType);

        // ===== UI CANVAS =====
        var canvasObj = new GameObject("Canvas");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        Type tmpType = FindType("TMPro.TextMeshProUGUI");

        // === Score Panel (top left) ===
        var scorePanel = MakePanel(canvasObj.transform, "ScorePanel",
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(15, -15), new Vector2(320, 120),
            new Color(0f, 0f, 0f, 0.5f));

        var scoreObj = MakeUIText(scorePanel.transform, "ScoreText", tmpType,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1f),
            new Vector2(0, -8), new Vector2(0, 55),
            "Puntos: 0", 44f, Color.white);

        var angleObj = MakeUIText(scorePanel.transform, "AngleText", tmpType,
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0f),
            new Vector2(0, 10), new Vector2(0, 45),
            "Ángulo: 50°", 32f, new Color(1f, 1f, 0.7f));

        // === Power panel (bottom left) ===
        var powerPanel = MakePanel(canvasObj.transform, "PowerPanel",
            new Vector2(0, 0), new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(15, 15), new Vector2(350, 85),
            new Color(0f, 0f, 0f, 0.5f));

        MakeUIText(powerPanel.transform, "PowerLabel", tmpType,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1f),
            new Vector2(0, -5), new Vector2(0, 30),
            "POTENCIA", 22f, new Color(1f, 1f, 1f, 0.7f));

        var pbBG = new GameObject("PowerBarBG");
        pbBG.transform.SetParent(powerPanel.transform, false);
        var pbBGRT = pbBG.AddComponent<RectTransform>();
        pbBGRT.anchorMin = new Vector2(0.03f, 0.1f);
        pbBGRT.anchorMax = new Vector2(0.97f, 0.52f);
        pbBGRT.offsetMin = Vector2.zero; pbBGRT.offsetMax = Vector2.zero;
        var pbBGImg = pbBG.AddComponent<Image>();
        pbBGImg.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

        var pbFill = new GameObject("PowerBarFill");
        pbFill.transform.SetParent(pbBG.transform, false);
        var pbFillRT = pbFill.AddComponent<RectTransform>();
        pbFillRT.anchorMin = Vector2.zero; pbFillRT.anchorMax = Vector2.one;
        pbFillRT.offsetMin = new Vector2(2, 2); pbFillRT.offsetMax = new Vector2(-2, -2);
        var pbFillImg = pbFill.AddComponent<Image>();
        pbFillImg.color = new Color(0.15f, 0.9f, 0.25f);
        pbFillImg.type = Image.Type.Filled;
        pbFillImg.fillMethod = Image.FillMethod.Horizontal;
        pbFillImg.fillAmount = 0f;

        var forceObj = MakeUIText(powerPanel.transform, "PowerValueText", tmpType,
            new Vector2(0, 0.1f), new Vector2(1, 0.52f), new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero,
            "Fuerza: 0.0", 20f, Color.white, true);

        // === Instructions (bottom right) ===
        var instrPanel = MakePanel(canvasObj.transform, "InstructionsPanel",
            new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0),
            new Vector2(-15, 15), new Vector2(340, 100),
            new Color(0f, 0f, 0f, 0.35f));

        MakeUIText(instrPanel.transform, "Instructions", tmpType,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero,
            "W / S  —  Ajustar ángulo\nESPACIO mantener  —  Cargar\nSoltar ESPACIO  —  ¡Lanzar!",
            19f, new Color(1f, 1f, 1f, 0.8f), true);

        // === Celebration Panel (fullscreen overlay, hidden by default) ===
        var celebPanel = new GameObject("CelebrationPanel");
        celebPanel.transform.SetParent(canvasObj.transform, false);
        var celebRT = celebPanel.AddComponent<RectTransform>();
        celebRT.anchorMin = Vector2.zero;
        celebRT.anchorMax = Vector2.one;
        celebRT.offsetMin = Vector2.zero;
        celebRT.offsetMax = Vector2.zero;
        var celebImg = celebPanel.AddComponent<Image>();
        celebImg.color = new Color(0f, 0f, 0f, 0.35f);

        // Celebration animator for pop-in effect
        Type celebAnimType = Type.GetType("CelebrationAnimator, Assembly-CSharp");
        if (celebAnimType != null)
            celebPanel.AddComponent(celebAnimType);

        // Inner content container
        var celebContent = new GameObject("CelebContent");
        celebContent.transform.SetParent(celebPanel.transform, false);
        var ccRT = celebContent.AddComponent<RectTransform>();
        ccRT.anchorMin = new Vector2(0.1f, 0.25f);
        ccRT.anchorMax = new Vector2(0.9f, 0.75f);
        ccRT.offsetMin = Vector2.zero;
        ccRT.offsetMax = Vector2.zero;
        var ccImg = celebContent.AddComponent<Image>();
        ccImg.color = new Color(0.05f, 0.02f, 0.15f, 0.85f);
        ccImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        ccImg.type = Image.Type.Sliced;

        // Stars decorations
        MakeUIText(celebContent.transform, "StarsTop", tmpType,
            new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1f),
            new Vector2(0, -10), new Vector2(0, 60),
            "★  ✦  ★  ✦  ★", 40f, new Color(1f, 0.85f, 0f));

        // Main celebration text
        MakeUIText(celebContent.transform, "CelebMainText", tmpType,
            new Vector2(0, 0.35f), new Vector2(1, 0.85f), new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero,
            "¡¡¡ CANASTA !!!", 72f, new Color(1f, 0.85f, 0f), true);

        // Sub text
        MakeUIText(celebContent.transform, "CelebSubText", tmpType,
            new Vector2(0, 0.05f), new Vector2(1, 0.35f), new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero,
            "+10 PUNTOS", 40f, new Color(1f, 1f, 1f, 0.9f), true);

        // Stars bottom
        MakeUIText(celebContent.transform, "StarsBottom", tmpType,
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0f),
            new Vector2(0, 10), new Vector2(0, 60),
            "✦  ★  ✦  ★  ✦", 40f, new Color(1f, 0.85f, 0f));

        celebPanel.SetActive(false);

        // Wire GM
        if (gmComp != null)
        {
            var gmSO = new SerializedObject(gmComp);

            if (tmpType != null)
            {
                var sc = scoreObj != null ? scoreObj.GetComponent(tmpType) : null;
                var an = angleObj != null ? angleObj.GetComponent(tmpType) : null;
                var pv = forceObj != null ? forceObj.GetComponent(tmpType) : null;
                if (sc != null) gmSO.FindProperty("scoreText").objectReferenceValue = sc;
                if (an != null) gmSO.FindProperty("angleText").objectReferenceValue = an;
                if (pv != null) gmSO.FindProperty("powerValueText").objectReferenceValue = pv;
            }
            gmSO.FindProperty("powerBarFill").objectReferenceValue = pbFillImg;
            gmSO.FindProperty("celebrationPanel").objectReferenceValue = celebPanel;
            gmSO.FindProperty("celebrationParticles").objectReferenceValue = ps;
            gmSO.ApplyModifiedProperties();
        }

        // Event System
        if (UnityEngine.Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Scene V3 rebuilt — bigger elements + celebration effects!");
    }

    // ===== SPRITE GENERATORS =====

    static Sprite CreateBasketballSprite(string name, int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = size / 2f;
        float r = size / 2f - 2f;
        Color orange = new Color(0.9f, 0.5f, 0.12f);
        Color darkOrange = new Color(0.6f, 0.3f, 0.05f);
        Color line = new Color(0.25f, 0.12f, 0.02f);

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                if (dist > r + 1f) { tex.SetPixel(x, y, Color.clear); continue; }
                if (dist > r) { tex.SetPixel(x, y, new Color(darkOrange.r, darkOrange.g, darkOrange.b, r + 1f - dist)); continue; }
                float shade = 1f - (dist / r) * 0.3f;
                float highlight = Mathf.Max(0, 1f - Vector2.Distance(new Vector2(x, y), new Vector2(c * 0.7f, c * 1.3f)) / (r * 0.6f));
                Color baseCol = Color.Lerp(darkOrange, orange, shade) + new Color(highlight * 0.2f, highlight * 0.15f, highlight * 0.05f, 0f);
                float nx = (x - c) / r;
                float ny = (y - c) / r;
                bool isLine = false;
                if (Mathf.Abs(ny) < 0.025f) isLine = true;
                if (Mathf.Abs(nx) < 0.025f) isLine = true;
                float curve1 = ny - (nx * nx * 0.8f - 0.4f);
                float curve2 = ny + (nx * nx * 0.8f - 0.4f);
                if (Mathf.Abs(curve1) < 0.035f || Mathf.Abs(curve2) < 0.035f) isLine = true;
                tex.SetPixel(x, y, isLine ? line : baseCol);
            }
        tex.Apply();
        return SaveSpriteTexture(name, tex, 256);
    }

    static Sprite CreateNetSprite(string name, int width, int height)
    {
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                tex.SetPixel(x, y, Color.clear);
        Color white = new Color(0.95f, 0.95f, 0.95f);
        int strings = 7;
        for (int s = 0; s <= strings; s++)
        {
            float topX = (float)s / strings * width;
            float bottomX = width * 0.25f + (float)s / strings * width * 0.5f;
            DrawLine(tex, (int)topX, height - 1, (int)bottomX, 0, white, 2);
        }
        for (int row = 0; row < 6; row++)
        {
            int y = height - 1 - (row + 1) * (height / 7);
            float t = (float)(row + 1) / 7f;
            int startX = (int)(width * t * 0.12f);
            int endX = width - startX;
            for (int x = startX; x < endX; x++)
            {
                if (x >= 0 && x < width && y >= 0 && y < height)
                    tex.SetPixel(x, y, new Color(white.r, white.g, white.b, 0.7f));
            }
        }
        tex.Apply();
        return SaveSpriteTexture(name, tex, 128);
    }

    static Sprite CreateBackboardSprite(string name, int width, int height)
    {
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        Color main = new Color(0.95f, 0.95f, 0.97f);
        Color border = new Color(0.3f, 0.3f, 0.35f);
        int bw = 3;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (x < bw || x >= width - bw || y < bw || y >= height - bw)
                    tex.SetPixel(x, y, border);
                else
                    tex.SetPixel(x, y, main);
            }
        tex.Apply();
        return SaveSpriteTexture(name, tex, 64);
    }

    static Sprite CreateCircleSprite(string name, int size, Color color)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = size / 2f; float r = size / 2f - 1f;
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                if (dist <= r) tex.SetPixel(x, y, color);
                else if (dist <= r + 1f) tex.SetPixel(x, y, new Color(color.r, color.g, color.b, r + 1f - dist));
                else tex.SetPixel(x, y, Color.clear);
            }
        tex.Apply();
        return SaveSpriteTexture(name, tex, 256);
    }

    static Sprite CreateSquareSprite(string name, int size, Color color)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, color);
        tex.Apply();
        return SaveSpriteTexture(name, tex, 64);
    }

    // ===== HELPERS =====

    static Sprite SaveSpriteTexture(string name, Texture2D tex, int ppu)
    {
        string path = $"Assets/Sprites/{name}.png";
        File.WriteAllBytes(Application.dataPath + $"/Sprites/{name}.png", tex.EncodeToPNG());
        AssetDatabase.Refresh();
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        if (imp != null) { imp.textureType = TextureImporterType.Sprite; imp.spritePixelsPerUnit = ppu; imp.filterMode = FilterMode.Bilinear; imp.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void DrawLine(Texture2D tex, int x0, int y0, int x1, int y1, Color color, int thickness)
    {
        int dx = Mathf.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
        int dy = -Mathf.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
        int err = dx + dy;
        while (true)
        {
            for (int t = -thickness / 2; t <= thickness / 2; t++)
            {
                int px = x0 + t;
                if (px >= 0 && px < tex.width && y0 >= 0 && y0 < tex.height)
                    tex.SetPixel(px, y0, color);
            }
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }
    }

    static GameObject MakeSprite(string name, Sprite sprite, Color color, Vector3 pos, Vector3 scale, int order)
    {
        var go = new GameObject(name);
        go.transform.position = pos; go.transform.localScale = scale;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.color = color; sr.sortingOrder = order;
        return go;
    }

    static GameObject CreateChild(GameObject parent, string name, Vector3 localPos, Vector3 localScale)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent.transform);
        obj.transform.localPosition = localPos; obj.transform.localScale = localScale;
        return obj;
    }

    static void MakeWall(string name, Vector3 pos, bool horizontal = false)
    {
        var w = new GameObject(name);
        w.transform.position = pos;
        w.transform.localScale = horizontal ? new Vector3(25f, 0.5f, 1f) : new Vector3(0.5f, 20f, 1f);
        w.AddComponent<BoxCollider2D>();
    }

    static PhysicsMaterial2D GetOrCreatePhysMat(string path, float bounce, float friction)
    {
        var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(path);
        if (mat != null) return mat;
        mat = new PhysicsMaterial2D(Path.GetFileNameWithoutExtension(path)) { bounciness = bounce, friction = friction };
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static GameObject MakePanel(Transform parent, string name,
        Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size, Color color)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        var img = obj.AddComponent<Image>();
        img.color = color;
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        img.type = Image.Type.Sliced;
        return obj;
    }

    static GameObject MakeUIText(Transform parent, string name, Type tmpType,
        Vector2 aMin, Vector2 aMax, Vector2 pivot,
        Vector2 pos, Vector2 size,
        string text, float fontSize, Color color, bool stretch = false)
    {
        var obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        var rt = obj.AddComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = pivot;
        if (stretch) { rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero; }
        else { rt.anchoredPosition = pos; rt.sizeDelta = size; }
        if (tmpType != null)
        {
            var comp = obj.AddComponent(tmpType);
            tmpType.GetProperty("text")?.SetValue(comp, text);
            tmpType.GetProperty("fontSize")?.SetValue(comp, fontSize);
            tmpType.GetProperty("color")?.SetValue(comp, color);
            var alignProp = tmpType.GetProperty("alignment");
            if (alignProp != null)
            {
                var alignType = FindType("TMPro.TextAlignmentOptions");
                if (alignType != null) alignProp.SetValue(comp, Enum.Parse(alignType, "Center"));
            }
        }
        return obj;
    }

    static Type FindType(string fullName)
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        { var t = asm.GetType(fullName); if (t != null) return t; }
        return null;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }
}
