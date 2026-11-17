
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

[CustomEditor(typeof(DirtPath))]
public class DirtPathEditor : Editor
{
    private DirtPath path;

    private void OnEnable()
    {
        path = (DirtPath)target;
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorGUILayout.Space(15);

        EditorGUILayout.LabelField(
            "Path Management",
            EditorStyles.boldLabel);

        EditorGUILayout.Space(5);

        // Delete scene object only
        GUI.backgroundColor = new Color(0.85f, 0.35f, 0.35f);

        if (GUILayout.Button(
            "Delete Scene Path",
            GUILayout.Height(32)))
        {
            DeleteScenePath();
        }

        EditorGUILayout.Space(5);

        // Delete prefab and associated mesh assets
        GUI.backgroundColor = new Color(0.7f, 0.2f, 0.2f);

        if (GUILayout.Button(
            "Delete Prefab & Mesh Assets",
            GUILayout.Height(32)))
        {
            DeletePrefabAndMesh();
        }

        GUI.backgroundColor = Color.white;

        EditorGUILayout.HelpBox(
            "Delete Scene Path removes only the selected GameObject.\n\n" +
            "Delete Prefab & Mesh Assets removes the saved prefab " +
            "and its mesh when it is safe to do so.",
            MessageType.Info);
    }

    private void DeleteScenePath()
    {
        bool confirm = EditorUtility.DisplayDialog(
            "Delete Scene Path?",
            "Are you sure you want to delete this path from the scene?\n\n" +
            "Saved prefab and mesh assets will remain untouched.",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        Undo.DestroyObjectImmediate(path.gameObject);
    }

    private void DeletePrefabAndMesh()
    {
        MeshFilter meshFilter = path.GetComponent<MeshFilter>();

        Mesh mesh = meshFilter != null
            ? meshFilter.sharedMesh
            : null;

        string meshPath = mesh != null
            ? AssetDatabase.GetAssetPath(mesh)
            : "";

        string prefabPath = FindPrefabPath(meshPath);

        if (string.IsNullOrEmpty(prefabPath))
        {
            EditorUtility.DisplayDialog(
                "Prefab Not Found",
                "Could not find a unique saved prefab belonging " +
                "to this path.\n\n" +
                "The scene object has not been deleted.",
                "OK");

            return;
        }

        bool confirm = EditorUtility.DisplayDialog(
            "Delete Prefab & Mesh Assets?",
            "This will delete:\n\n" +
            "Prefab: " + prefabPath + "\n" +
            "Mesh: " + (string.IsNullOrEmpty(meshPath)
                ? "No separate mesh asset found"
                : meshPath) +
            "\n\nThe selected scene object will also be deleted.\n\n" +
            "This action cannot be undone.",
            "Delete Everything",
            "Cancel");

        if (!confirm)
            return;

        // Delete prefab asset
        if (!AssetDatabase.DeleteAsset(prefabPath))
        {
            EditorUtility.DisplayDialog(
                "Delete Failed",
                "Unity could not delete the prefab asset.",
                "OK");

            return;
        }

        // Delete scene object
        DestroyImmediate(path.gameObject);

        // Check whether the mesh is still used elsewhere
        if (!string.IsNullOrEmpty(meshPath))
        {
            if (IsMeshUsedElsewhere(meshPath, prefabPath))
            {
                Debug.Log(
                    "Prefab deleted. Mesh was kept because " +
                    "it is still referenced elsewhere: " + meshPath);
            }
            else
            {
                AssetDatabase.DeleteAsset(meshPath);
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log(
            "Path prefab and scene object deleted successfully.");
    }

    private string FindPrefabPath(string meshPath)
    {
        if (string.IsNullOrEmpty(meshPath))
            return "";

        // First check whether this is a prefab instance
        GameObject source =
            PrefabUtility.GetCorrespondingObjectFromSource(
                path.gameObject);

        if (source != null)
        {
            string sourcePath = AssetDatabase.GetAssetPath(source);

            if (!string.IsNullOrEmpty(sourcePath))
                return sourcePath;
        }

        // Our PathEditor saves the original scene object separately.
        // Find the saved prefab through its associated mesh.
        string[] prefabGUIDs =
            AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" });

        List<string> matches = new List<string>();

        foreach (string guid in prefabGUIDs)
        {
            string candidatePath =
                AssetDatabase.GUIDToAssetPath(guid);

            string[] dependencies =
                AssetDatabase.GetDependencies(candidatePath, false);

            foreach (string dependency in dependencies)
            {
                if (dependency == meshPath)
                {
                    GameObject prefab =
                        AssetDatabase.LoadAssetAtPath<GameObject>(
                            candidatePath);

                    if (prefab != null &&
                        prefab.GetComponent<DirtPath>() != null)
                    {
                        matches.Add(candidatePath);
                    }

                    break;
                }
            }
        }

        // Never guess if multiple prefabs use the same mesh
        return matches.Count == 1 ? matches[0] : "";
    }

    private bool IsMeshUsedElsewhere(
        string meshPath,
        string deletedPrefabPath)
    {
        // Check other prefab and scene assets
        string[] assetGUIDs = AssetDatabase.FindAssets(
            "t:Prefab t:Scene");

        foreach (string guid in assetGUIDs)
        {
            string assetPath =
                AssetDatabase.GUIDToAssetPath(guid);

            if (assetPath == deletedPrefabPath)
                continue;

            string[] dependencies =
                AssetDatabase.GetDependencies(assetPath, false);

            foreach (string dependency in dependencies)
            {
                if (dependency == meshPath)
                    return true;
            }
        }

        // Check other currently loaded scene objects
        MeshFilter[] filters =
            Resources.FindObjectsOfTypeAll<MeshFilter>();

        foreach (MeshFilter filter in filters)
        {
            if (filter == null ||
                filter.gameObject == path.gameObject)
                continue;

            if (filter.sharedMesh != null &&
                AssetDatabase.GetAssetPath(filter.sharedMesh) == meshPath)
            {
                return true;
            }
        }

        return false;
    }
}
