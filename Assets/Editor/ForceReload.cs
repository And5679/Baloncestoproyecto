using UnityEditor;
using UnityEngine;

public class ForceReload
{
    public static void Execute()
    {
        AssetDatabase.SaveAssets();
        EditorUtility.RequestScriptReload();
        Debug.Log("Script reload requested");
    }
}
