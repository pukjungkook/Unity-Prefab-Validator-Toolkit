using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class PrefabValidatorWindow : EditorWindow
{
    private static readonly List<string> validationResults = new List<string>();
    private Vector2 scrollPosition;

    [MenuItem("Assets/Pipeline Tools/Validate Prefabs")]
    private static void ValidatePrefabs()
    {
        validationResults.Clear();

        List<string> prefabPaths = GetSelectedPrefabPaths();

        if (prefabPaths.Count == 0)
        {
            validationResults.Add("No prefabs found in selected assets or folders.");
            ShowWindow();
            return;
        }

        foreach (string prefabPath in prefabPaths)
        {
            ValidatePrefab(prefabPath);
        }

        ShowWindow();
    }

    private static List<string> GetSelectedPrefabPaths()
    {
        string[] selectedPaths = Selection.assetGUIDs.Length > 0
            ? System.Array.ConvertAll(Selection.assetGUIDs, AssetDatabase.GUIDToAssetPath)
            : new string[0];

        List<string> prefabPaths = new List<string>();

        foreach (string path in selectedPaths)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { path });

                foreach (string guid in guids)
                {
                    prefabPaths.Add(AssetDatabase.GUIDToAssetPath(guid));
                }
            }
            else if (path.EndsWith(".prefab"))
            {
                prefabPaths.Add(path);
            }
        }

        return prefabPaths;
    }

    private static void ValidatePrefab(string prefabPath)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

        if (prefab == null)
        {
            return;
        }

        bool hasIssue = false;

        Component[] components = prefab.GetComponentsInChildren<Component>(true);

        foreach (Component component in components)
        {
            if (component == null)
            {
                validationResults.Add($"⚠ {prefab.name} has a missing script.");
                hasIssue = true;
                break;
            }
        }

        Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer renderer in renderers)
        {
            if (renderer.sharedMaterials == null || renderer.sharedMaterials.Length == 0)
            {
                validationResults.Add($"⚠ {prefab.name} has a renderer with no materials assigned.");
                hasIssue = true;
                continue;
            }

            foreach (Material material in renderer.sharedMaterials)
            {
                if (material == null)
                {
                    validationResults.Add($"⚠ {prefab.name} has a renderer with missing material.");
                    hasIssue = true;
                    break;
                }
            }
        }

        if (!hasIssue)
        {
            validationResults.Add($"✅ {prefab.name} passed prefab validation.");
        }
    }

    private static void ShowWindow()
    {
        PrefabValidatorWindow window = GetWindow<PrefabValidatorWindow>();
        window.titleContent = new GUIContent("Prefab Validation");
        window.Show();
    }

    private void OnGUI()
    {
        GUILayout.Label("Prefab Validation Results", EditorStyles.boldLabel);
        GUILayout.Space(10);

        scrollPosition = GUILayout.BeginScrollView(scrollPosition);

        foreach (string result in validationResults)
        {
            GUILayout.Label(result, EditorStyles.wordWrappedLabel);
        }

        GUILayout.EndScrollView();
    }
}