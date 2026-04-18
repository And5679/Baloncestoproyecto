using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class AddBackground
{
    public static void Execute()
    {
        Sprite square = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        // Background - sky/court gradient
        var bg = new GameObject("Background");
        bg.transform.position = new Vector3(0f, 1f, 5f);
        bg.transform.localScale = new Vector3(22f, 14f, 1f);
        var bgSR = bg.AddComponent<SpriteRenderer>();
        bgSR.sprite = square;
        bgSR.color = new Color(0.18f, 0.32f, 0.55f);
        bgSR.sortingOrder = -10;

        // Court floor detail
        var courtFloor = new GameObject("CourtFloor");
        courtFloor.transform.position = new Vector3(0f, -3.2f, 4f);
        courtFloor.transform.localScale = new Vector3(22f, 4f, 1f);
        var cfSR = courtFloor.AddComponent<SpriteRenderer>();
        cfSR.sprite = square;
        cfSR.color = new Color(0.72f, 0.52f, 0.3f);
        cfSR.sortingOrder = -9;

        // Court lines
        var courtLine = new GameObject("CourtLine");
        courtLine.transform.position = new Vector3(0f, -1.2f, 3f);
        courtLine.transform.localScale = new Vector3(22f, 0.05f, 1f);
        var clSR = courtLine.AddComponent<SpriteRenderer>();
        clSR.sprite = square;
        clSR.color = Color.white;
        clSR.sortingOrder = -8;

        // Hoop pole
        var pole = new GameObject("HoopPole");
        pole.transform.position = new Vector3(5.85f, -0.5f, 2f);
        pole.transform.localScale = new Vector3(0.12f, 5f, 1f);
        var poleSR = pole.AddComponent<SpriteRenderer>();
        poleSR.sprite = square;
        poleSR.color = new Color(0.5f, 0.5f, 0.55f);
        poleSR.sortingOrder = -5;

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Background elements added!");
    }
}
