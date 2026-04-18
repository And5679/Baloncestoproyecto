using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using System;
using System.IO;

public class AddBasketballLogo
{
    public static void Execute()
    {
        // Find canvas
        var canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>();
        if (canvas == null) { Debug.LogError("No canvas found!"); return; }

        // Generate basketball logo sprite (bigger, 512px)
        EnsureFolder("Assets", "Sprites");
        Sprite logoSprite = CreateBasketballLogoSprite("BasketballLogo", 512);

        // Create logo panel at top center
        var logoPanel = new GameObject("LogoPanel");
        logoPanel.transform.SetParent(canvas.transform, false);
        var lpRT = logoPanel.AddComponent<RectTransform>();
        lpRT.anchorMin = new Vector2(0.5f, 1f);
        lpRT.anchorMax = new Vector2(0.5f, 1f);
        lpRT.pivot = new Vector2(0.5f, 1f);
        lpRT.anchoredPosition = new Vector2(0f, -8f);
        lpRT.sizeDelta = new Vector2(500f, 90f);

        // Dark background panel
        var panelBG = logoPanel.AddComponent<Image>();
        panelBG.color = new Color(0.08f, 0.02f, 0.18f, 0.75f);
        panelBG.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        panelBG.type = Image.Type.Sliced;

        // Orange/gold border using an outline-like inner panel
        var borderPanel = new GameObject("Border");
        borderPanel.transform.SetParent(logoPanel.transform, false);
        var bpRT = borderPanel.AddComponent<RectTransform>();
        bpRT.anchorMin = Vector2.zero;
        bpRT.anchorMax = Vector2.one;
        bpRT.offsetMin = new Vector2(2, 2);
        bpRT.offsetMax = new Vector2(-2, -2);
        var bpImg = borderPanel.AddComponent<Image>();
        bpImg.color = new Color(0.1f, 0.03f, 0.2f, 0.85f);
        bpImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        bpImg.type = Image.Type.Sliced;

        // Orange accent line at top
        var topLine = new GameObject("TopAccent");
        topLine.transform.SetParent(logoPanel.transform, false);
        var tlRT = topLine.AddComponent<RectTransform>();
        tlRT.anchorMin = new Vector2(0.05f, 1f);
        tlRT.anchorMax = new Vector2(0.95f, 1f);
        tlRT.pivot = new Vector2(0.5f, 1f);
        tlRT.anchoredPosition = Vector2.zero;
        tlRT.sizeDelta = new Vector2(0, 3f);
        var tlImg = topLine.AddComponent<Image>();
        tlImg.color = new Color(0.92f, 0.45f, 0.08f);

        // Bottom accent line
        var botLine = new GameObject("BotAccent");
        botLine.transform.SetParent(logoPanel.transform, false);
        var blRT = botLine.AddComponent<RectTransform>();
        blRT.anchorMin = new Vector2(0.05f, 0f);
        blRT.anchorMax = new Vector2(0.95f, 0f);
        blRT.pivot = new Vector2(0.5f, 0f);
        blRT.anchoredPosition = Vector2.zero;
        blRT.sizeDelta = new Vector2(0, 3f);
        var blImg = botLine.AddComponent<Image>();
        blImg.color = new Color(0.92f, 0.45f, 0.08f);

        // Basketball icon (left side)
        var ballIcon = new GameObject("BallIcon");
        ballIcon.transform.SetParent(logoPanel.transform, false);
        var biRT = ballIcon.AddComponent<RectTransform>();
        biRT.anchorMin = new Vector2(0f, 0.5f);
        biRT.anchorMax = new Vector2(0f, 0.5f);
        biRT.pivot = new Vector2(0f, 0.5f);
        biRT.anchoredPosition = new Vector2(15f, 0f);
        biRT.sizeDelta = new Vector2(65f, 65f);
        var biImg = ballIcon.AddComponent<Image>();
        biImg.sprite = logoSprite;
        biImg.color = Color.white;
        biImg.preserveAspect = true;

        // Basketball icon (right side)
        var ballIcon2 = new GameObject("BallIcon2");
        ballIcon2.transform.SetParent(logoPanel.transform, false);
        var bi2RT = ballIcon2.AddComponent<RectTransform>();
        bi2RT.anchorMin = new Vector2(1f, 0.5f);
        bi2RT.anchorMax = new Vector2(1f, 0.5f);
        bi2RT.pivot = new Vector2(1f, 0.5f);
        bi2RT.anchoredPosition = new Vector2(-15f, 0f);
        bi2RT.sizeDelta = new Vector2(65f, 65f);
        var bi2Img = ballIcon2.AddComponent<Image>();
        bi2Img.sprite = logoSprite;
        bi2Img.color = Color.white;
        bi2Img.preserveAspect = true;

        // Title text
        Type tmpType = FindType("TMPro.TextMeshProUGUI");
        if (tmpType != null)
        {
            var titleObj = new GameObject("TitleText");
            titleObj.transform.SetParent(logoPanel.transform, false);
            var tRT = titleObj.AddComponent<RectTransform>();
            tRT.anchorMin = new Vector2(0.18f, 0.45f);
            tRT.anchorMax = new Vector2(0.82f, 1f);
            tRT.offsetMin = Vector2.zero;
            tRT.offsetMax = Vector2.zero;
            var comp = titleObj.AddComponent(tmpType);
            tmpType.GetProperty("text")?.SetValue(comp, "TIRO LIBRE");
            tmpType.GetProperty("fontSize")?.SetValue(comp, 42f);
            tmpType.GetProperty("color")?.SetValue(comp, new Color(1f, 0.85f, 0.15f));
            tmpType.GetProperty("fontStyle")?.SetValue(comp, 1); // Bold
            var alignType = FindType("TMPro.TextAlignmentOptions");
            if (alignType != null)
                tmpType.GetProperty("alignment")?.SetValue(comp, Enum.Parse(alignType, "Center"));

            // Subtitle
            var subObj = new GameObject("SubtitleText");
            subObj.transform.SetParent(logoPanel.transform, false);
            var sRT = subObj.AddComponent<RectTransform>();
            sRT.anchorMin = new Vector2(0.18f, 0f);
            sRT.anchorMax = new Vector2(0.82f, 0.5f);
            sRT.offsetMin = Vector2.zero;
            sRT.offsetMax = Vector2.zero;
            var sComp = subObj.AddComponent(tmpType);
            tmpType.GetProperty("text")?.SetValue(sComp, "🏀  BASKETBALL  CHALLENGE  🏀");
            tmpType.GetProperty("fontSize")?.SetValue(sComp, 16f);
            tmpType.GetProperty("color")?.SetValue(sComp, new Color(1f, 1f, 1f, 0.7f));
            if (alignType != null)
                tmpType.GetProperty("alignment")?.SetValue(sComp, Enum.Parse(alignType, "Center"));
        }

        // Star decorations left
        if (tmpType != null)
        {
            var starL = new GameObject("StarLeft");
            starL.transform.SetParent(logoPanel.transform, false);
            var slRT = starL.AddComponent<RectTransform>();
            slRT.anchorMin = new Vector2(0f, 0.5f);
            slRT.anchorMax = new Vector2(0f, 0.5f);
            slRT.pivot = new Vector2(0f, 0.5f);
            slRT.anchoredPosition = new Vector2(80f, 0f);
            slRT.sizeDelta = new Vector2(30f, 50f);
            var slComp = starL.AddComponent(tmpType);
            tmpType.GetProperty("text")?.SetValue(slComp, "★");
            tmpType.GetProperty("fontSize")?.SetValue(slComp, 28f);
            tmpType.GetProperty("color")?.SetValue(slComp, new Color(0.92f, 0.45f, 0.08f));
            var alignType = FindType("TMPro.TextAlignmentOptions");
            if (alignType != null)
                tmpType.GetProperty("alignment")?.SetValue(slComp, Enum.Parse(alignType, "Center"));

            var starR = new GameObject("StarRight");
            starR.transform.SetParent(logoPanel.transform, false);
            var srRT = starR.AddComponent<RectTransform>();
            srRT.anchorMin = new Vector2(1f, 0.5f);
            srRT.anchorMax = new Vector2(1f, 0.5f);
            srRT.pivot = new Vector2(1f, 0.5f);
            srRT.anchoredPosition = new Vector2(-80f, 0f);
            srRT.sizeDelta = new Vector2(30f, 50f);
            var srComp = starR.AddComponent(tmpType);
            tmpType.GetProperty("text")?.SetValue(srComp, "★");
            tmpType.GetProperty("fontSize")?.SetValue(srComp, 28f);
            tmpType.GetProperty("color")?.SetValue(srComp, new Color(0.92f, 0.45f, 0.08f));
            if (alignType != null)
                tmpType.GetProperty("alignment")?.SetValue(srComp, Enum.Parse(alignType, "Center"));
        }

        EditorSceneManager.SaveOpenScenes();
        Debug.Log("Basketball logo added at top center!");
    }

    static Sprite CreateBasketballLogoSprite(string name, int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float c = size / 2f;
        float r = size / 2f - 4f;
        Color orange = new Color(0.92f, 0.52f, 0.14f);
        Color darkOrange = new Color(0.65f, 0.32f, 0.06f);
        Color line = new Color(0.2f, 0.08f, 0.01f);

        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                if (dist > r + 2f) { tex.SetPixel(x, y, Color.clear); continue; }
                // Dark outline ring
                if (dist > r - 2f && dist <= r + 2f)
                {
                    float a = dist > r ? Mathf.Clamp01(r + 2f - dist) : 1f;
                    tex.SetPixel(x, y, new Color(darkOrange.r * 0.4f, darkOrange.g * 0.4f, darkOrange.b * 0.4f, a));
                    continue;
                }

                // Shading + highlight
                float shade = 1f - (dist / r) * 0.35f;
                float hlDist = Vector2.Distance(new Vector2(x, y), new Vector2(c * 0.65f, c * 1.35f));
                float highlight = Mathf.Max(0, 1f - hlDist / (r * 0.55f));
                Color baseCol = Color.Lerp(darkOrange, orange, shade);
                baseCol += new Color(highlight * 0.25f, highlight * 0.18f, highlight * 0.06f, 0f);

                // Ball seam lines (thicker for logo)
                float nx = (x - c) / r;
                float ny = (y - c) / r;
                bool isLine = false;
                float lineW = 0.04f;
                if (Mathf.Abs(ny) < lineW) isLine = true;
                if (Mathf.Abs(nx) < lineW) isLine = true;
                float curve1 = ny - (nx * nx * 0.8f - 0.4f);
                float curve2 = ny + (nx * nx * 0.8f - 0.4f);
                if (Mathf.Abs(curve1) < 0.05f || Mathf.Abs(curve2) < 0.05f) isLine = true;

                tex.SetPixel(x, y, isLine ? line : baseCol);
            }
        tex.Apply();

        string path = $"Assets/Sprites/{name}.png";
        File.WriteAllBytes(Application.dataPath + $"/Sprites/{name}.png", tex.EncodeToPNG());
        AssetDatabase.Refresh();
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        if (imp != null)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = 512;
            imp.filterMode = FilterMode.Bilinear;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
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
