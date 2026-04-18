using UnityEngine;
using UnityEditor;

public class FixInputSettings
{
    public static void Execute()
    {
        // Set Active Input Handling to "Both" (0 = Old, 1 = New, 2 = Both)
        var playerSettings = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        var inputProp = playerSettings.FindProperty("activeInputHandler");
        if (inputProp != null)
        {
            inputProp.intValue = 2; // Both
            playerSettings.ApplyModifiedProperties();
            Debug.Log("Input handling set to 'Both' (legacy + new)");
        }
        else
        {
            Debug.LogError("Could not find activeInputHandler property");
        }
    }
}
