using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class FixNetVisual
{
    public static void Execute()
    {
        EnsureFolder("Assets", "Sprites");

        // Generate improved net sprite — starts exactly at top edge, no extra above
        Sprite newNetSprite = CreateImprovedNetSprite("Net", 128, 256);

        // Find the Hoop object
        var hoop = GameObject.Find("Hoop");
        if (hoop == null) { Debug.LogError("Hoop not found!"); return; }

        // Find and fix the Net child
        var netTransform = hoop.transform.Find("Net");
        if (netTransform == null) { Debug.LogError("Net not found in Hoop!"); return; }

        var netSR = netTransform.GetComponent<SpriteRenderer>();
        if (netSR != null)
        {
            netSR.sprite = newNetSprite;
            netSR.color = new Color(1f, 1f, 1f, 0.85f);
            netSR.sortingOrder = -1; // Behind the rim
        }

        // Net sprite is 128x256 with PPU 128, so natural size = 1 x 2 world units
        // With parent scale 1.5, effective size = scale * naturalSize * parentScale
        // We want the TOP of the net to be right at the bottom edge of the rim
        // Rim is at localY = -0.18, rim height ~0.12, so bottom of rim ~ -0.24
        // Net should start (top) at ~-0.24
        // If net scale Y = 0.55 → height = 0.55 * 2 = 1.1 local units
        // Top of net = center.y + halfHeight = center.y + 0.55
        // We want top at -0.24 → center.y = -0.24 - 0.55 = -0.79

        netTransform.localPosition = new Vector3(0.1f, -0.79f, 0f);
        netTransform.localScale = new Vector3(0.65f, 0.55f, 1f);

        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        Debug.Log("Net visual fixed! Net now hangs below the rim properly.");
    }

    static Sprite CreateImprovedNetSprite(string name, int width, int height)
    {
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);

        // Clear all pixels
        Color clear = Color.clear;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                tex.SetPixel(x, y, clear);

        Color white = new Color(0.95f, 0.95f, 0.95f);
        Color whiteFade = new Color(0.9f, 0.9f, 0.9f, 0.6f);

        // Net shape: wide at top (full width), narrow at bottom (30% width)
        // Top edge is at y = height-1, bottom edge at y = 0
        int strings = 8;
        float topWidthRatio = 0.95f;  // Use 95% of width at top
        float botWidthRatio = 0.25f;  // 25% of width at bottom

        // Vertical net strings — go from top to bottom with taper
        for (int s = 0; s <= strings; s++)
        {
            float t = (float)s / strings;
            // Top X position (spread across full width)
            float topLeft = width * (1f - topWidthRatio) / 2f;
            float topRight = width - topLeft;
            float topX = Mathf.Lerp(topLeft, topRight, t);

            // Bottom X position (narrower)
            float botLeft = width * (1f - botWidthRatio) / 2f;
            float botRight = width - botLeft;
            float botX = Mathf.Lerp(botLeft, botRight, t);

            // Start from y = height - 1 (top pixel, right at the edge)
            DrawLineAA(tex, (int)topX, height - 1, (int)botX, 2, white, 1);
        }

        // Horizontal cross strings (knots in the net)
        int rows = 7;
        for (int row = 1; row <= rows; row++)
        {
            float rowT = (float)row / (rows + 1);
            int y = height - 1 - (int)(rowT * height);

            // Width at this row (interpolate between top and bottom width)
            float wRatio = Mathf.Lerp(topWidthRatio, botWidthRatio, rowT);
            int startX = (int)(width * (1f - wRatio) / 2f);
            int endX = width - startX;

            // Draw slightly thicker for diamond pattern look
            Color rowCol = row % 2 == 0 ? whiteFade : new Color(0.93f, 0.93f, 0.93f, 0.75f);
            for (int x = startX; x < endX; x++)
            {
                if (x >= 0 && x < width && y >= 0 && y < height)
                {
                    tex.SetPixel(x, y, rowCol);
                    if (y - 1 >= 0) tex.SetPixel(x, y - 1, new Color(rowCol.r, rowCol.g, rowCol.b, rowCol.a * 0.4f));
                }
            }
        }

        tex.Apply();

        string path = $"Assets/Sprites/{name}.png";
        File.WriteAllBytes(Application.dataPath + $"/Sprites/{name}.png", tex.EncodeToPNG());
        AssetDatabase.Refresh();
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        if (imp != null)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = 128;
            imp.filterMode = FilterMode.Bilinear;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static void DrawLineAA(Texture2D tex, int x0, int y0, int x1, int y1, Color color, int thickness)
    {
        int dx = Mathf.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
        int dy = -Mathf.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
        int err = dx + dy;
        while (true)
        {
            for (int t = -thickness; t <= thickness; t++)
            {
                int px = x0 + t;
                if (px >= 0 && px < tex.width && y0 >= 0 && y0 < tex.height)
                {
                    float alpha = t == 0 ? 1f : 0.45f;
                    Color existing = tex.GetPixel(px, y0);
                    Color blended = new Color(
                        Mathf.Max(existing.r, color.r),
                        Mathf.Max(existing.g, color.g),
                        Mathf.Max(existing.b, color.b),
                        Mathf.Max(existing.a, color.a * alpha));
                    tex.SetPixel(px, y0, blended);
                }
            }
            if (x0 == x1 && y0 == y1) break;
            int e2 = 2 * err;
            if (e2 >= dy) { err += dy; x0 += sx; }
            if (e2 <= dx) { err += dx; y0 += sy; }
        }
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }
}
