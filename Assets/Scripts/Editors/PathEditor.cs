
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Path))]
public class PathEditor : Editor
{
    private Path path;
    private bool isDrawing;

    private SerializedProperty width;
    private SerializedProperty splineResolution;
    private SerializedProperty widthSegments;

    private SerializedProperty terrainLayer;
    private SerializedProperty terrainOffset;
    private SerializedProperty terrainRayHeight;
    private SerializedProperty terrainRayDistance;

    private SerializedProperty enableTextureBlending;
    private SerializedProperty edgeBlendWidth;
    private SerializedProperty startFadeLength;
    private SerializedProperty endFadeLength;

    private SerializedProperty irregularEdges;
    private SerializedProperty edgeVariation;
    private SerializedProperty edgeNoiseScale;

    private SerializedProperty pathMaterial;
    private SerializedProperty points;

    private bool pathFoldout = true;
    private bool terrainFoldout = false;
    private bool appearanceFoldout = true;
    private bool materialFoldout = true;
    private bool pointsFoldout = true;

    private void OnEnable()
    {
        path = (Path)target;

        width = serializedObject.FindProperty("width");
        splineResolution = serializedObject.FindProperty("splineResolution");
        widthSegments = serializedObject.FindProperty("widthSegments");

        terrainLayer = serializedObject.FindProperty("terrainLayer");
        terrainOffset = serializedObject.FindProperty("terrainOffset");
        terrainRayHeight = serializedObject.FindProperty("terrainRayHeight");
        terrainRayDistance = serializedObject.FindProperty("terrainRayDistance");

        enableTextureBlending = serializedObject.FindProperty("enableTextureBlending");
        edgeBlendWidth = serializedObject.FindProperty("edgeBlendWidth");
        startFadeLength = serializedObject.FindProperty("startFadeLength");
        endFadeLength = serializedObject.FindProperty("endFadeLength");

        irregularEdges = serializedObject.FindProperty("irregularEdges");
        edgeVariation = serializedObject.FindProperty("edgeVariation");
        edgeNoiseScale = serializedObject.FindProperty("edgeNoiseScale");

        pathMaterial = serializedObject.FindProperty("pathMaterial");
        points = serializedObject.FindProperty("points");

        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.Space(5);

        DrawHeader();

        EditorGUILayout.Space(10);

        DrawPathSettings();
        DrawTerrainSettings();
        DrawAppearanceSettings();
        DrawMaterialSettings();
        DrawPointsSettings();

        EditorGUILayout.Space(10);

        DrawPathActions();

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawHeader()
    {
        EditorGUILayout.LabelField(
            "DIRT PATH TOOL",
            EditorStyles.boldLabel);

        EditorGUILayout.LabelField(
            "Create and customize terrain paths.",
            EditorStyles.miniLabel);

        EditorGUILayout.Space(5);

        if (isDrawing)
        {
            EditorGUILayout.HelpBox(
                "Drawing Mode Active - Click on terrain to add points.",
                MessageType.Info);
        }
        else
        {
            EditorGUILayout.HelpBox(
                "Ready to create your path.",
                MessageType.None);
        }
    }

    private void DrawPathSettings()
    {
        pathFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(
            pathFoldout, "Path Settings");

        if (pathFoldout)
        {
            EditorGUI.indentLevel++;

            EditorGUILayout.PropertyField(width);
            EditorGUILayout.PropertyField(splineResolution);
            EditorGUILayout.PropertyField(widthSegments);

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    private void DrawTerrainSettings()
    {
        terrainFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(
            terrainFoldout, "Terrain Settings");

        if (terrainFoldout)
        {
            EditorGUI.indentLevel++;

            EditorGUILayout.PropertyField(terrainLayer);
            EditorGUILayout.PropertyField(terrainOffset);
            EditorGUILayout.PropertyField(terrainRayHeight);
            EditorGUILayout.PropertyField(terrainRayDistance);

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    private void DrawAppearanceSettings()
    {
        appearanceFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(
            appearanceFoldout, "Appearance");

        if (appearanceFoldout)
        {
            EditorGUI.indentLevel++;

            EditorGUILayout.Space(3);

            EditorGUILayout.LabelField(
                "Texture Blending",
                EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(enableTextureBlending);

            if (enableTextureBlending.boolValue)
            {
                EditorGUILayout.PropertyField(edgeBlendWidth);
                EditorGUILayout.PropertyField(startFadeLength);
                EditorGUILayout.PropertyField(endFadeLength);
            }

            EditorGUILayout.Space(8);

            EditorGUILayout.LabelField(
                "Natural Edges",
                EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(irregularEdges);

            if (irregularEdges.boolValue)
            {
                EditorGUILayout.PropertyField(edgeVariation);
                EditorGUILayout.PropertyField(edgeNoiseScale);
            }

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    private void DrawMaterialSettings()
    {
        materialFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(
            materialFoldout, "Material");

        if (materialFoldout)
        {
            EditorGUI.indentLevel++;

            EditorGUILayout.PropertyField(
                pathMaterial,
                new GUIContent("Path Material"));

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    private void DrawPointsSettings()
    {
        int pointCount = points.arraySize;

        pointsFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(
            pointsFoldout,
            $"Control Points ({pointCount})");

        if (pointsFoldout)
        {
            EditorGUI.indentLevel++;

            EditorGUILayout.PropertyField(
                points,
                new GUIContent("Points"),
                true);

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    private void DrawPathActions()
    {
        EditorGUILayout.LabelField(
            "Path Actions",
            EditorStyles.boldLabel);

        EditorGUILayout.Space(4);

        GUI.backgroundColor = new Color(0.35f, 0.75f, 0.45f);

        if (GUILayout.Button(
            isDrawing ? "Drawing Active" : "Draw Path",
            GUILayout.Height(32)))
        {
            isDrawing = true;
            SceneView.RepaintAll();
        }

        GUI.backgroundColor = Color.white;

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Generate Preview"))
        {
            Undo.RecordObject(path, "Generate Path");

            path.GenerateMesh();

            EditorUtility.SetDirty(path);
            SceneView.RepaintAll();
        }

        if (GUILayout.Button("Stop Drawing"))
        {
            isDrawing = false;
            SceneView.RepaintAll();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(4);

        GUI.backgroundColor = new Color(0.3f, 0.65f, 0.9f);

        if (GUILayout.Button(
            "Finish Path",
            GUILayout.Height(32)))
        {
            FinishPath();
        }

        GUI.backgroundColor = Color.white;
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (path == null)
            return;

        DrawCurve();
        DrawPoints();

        if (isDrawing)
            HandleDrawing();
    }

    private void DrawCurve()
    {
        List<Vector3> centerline = path.GetCenterlinePoints();

        if (centerline.Count < 2)
            return;

        Handles.color = Color.yellow;

        for (int i = 0; i < centerline.Count - 1; i++)
        {
            Vector3 a = path.transform.TransformPoint(centerline[i]);
            Vector3 b = path.transform.TransformPoint(centerline[i + 1]);

            Handles.DrawLine(a, b);
        }
    }

    private void DrawPoints()
    {
        if (path.points == null)
            return;

        for (int i = 0; i < path.points.Length; i++)
        {
            Vector3 worldPoint =
                path.transform.TransformPoint(path.points[i]);

            float size =
                HandleUtility.GetHandleSize(worldPoint) * 0.08f;

            Handles.color = Color.cyan;

            Handles.SphereHandleCap(
                0,
                worldPoint,
                Quaternion.identity,
                size,
                EventType.Repaint);

            Handles.Label(
                worldPoint + Vector3.up * size * 1.5f,
                i.ToString());
        }
    }

    private void HandleDrawing()
    {
        Event e = Event.current;

        if (e.type != EventType.MouseDown ||
            e.button != 0 ||
            e.alt)
            return;

        Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            Mathf.Infinity,
            path.terrainLayer,
            QueryTriggerInteraction.Ignore))
        {
            AddPoint(hit.point);
            e.Use();
        }
    }

    private void AddPoint(Vector3 worldPoint)
    {
        Vector3 localPoint =
            path.transform.InverseTransformPoint(worldPoint);

        Undo.RecordObject(path, "Add Path Point");

        List<Vector3> newPoints =
            new List<Vector3>(path.points ?? new Vector3[0]);

        newPoints.Add(localPoint);
        path.points = newPoints.ToArray();

        path.GenerateMesh();

        EditorUtility.SetDirty(path);
        serializedObject.Update();

        SceneView.RepaintAll();
        Repaint();
    }

    private void FinishPath()
    {
        if (path.points == null || path.points.Length < 2)
        {
            EditorUtility.DisplayDialog(
                "Cannot Finish Path",
                "Add at least 2 path points first.",
                "OK");

            return;
        }

        path.GenerateMesh();

        GameObject finished = new GameObject("DirtPath");

        finished.transform.position = path.transform.position;
        finished.transform.rotation = path.transform.rotation;
        finished.transform.localScale = path.transform.localScale;

        DirtPath dirtPath = finished.AddComponent<DirtPath>();

        CopySettings(path, dirtPath);

        MeshRenderer sourceRenderer =
            path.GetComponent<MeshRenderer>();

        MeshRenderer destinationRenderer =
            finished.GetComponent<MeshRenderer>();

        if (sourceRenderer != null)
        {
            destinationRenderer.sharedMaterials =
                sourceRenderer.sharedMaterials;
        }

        dirtPath.GenerateMesh();

        MeshFilter destinationFilter =
            finished.GetComponent<MeshFilter>();

        if (destinationFilter.sharedMesh == null)
        {
            DestroyImmediate(finished);

            Debug.LogError(
                "Finished path mesh generation failed.");

            return;
        }

        if (!SaveAsPrefab(finished))
        {
            Debug.LogError(
                "Prefab saving failed. The scene object was kept.");

            Undo.RegisterCreatedObjectUndo(
                finished, "Create Dirt Path");

            Selection.activeGameObject = finished;
            return;
        }

        Undo.RegisterCreatedObjectUndo(
            finished, "Create Dirt Path");

        Selection.activeGameObject = finished;

        Undo.RecordObject(path, "Clear Finished Path");

        path.points = new Vector3[0];
        path.GenerateMesh();

        EditorUtility.SetDirty(path);

        isDrawing = false;

        serializedObject.Update();

        SceneView.RepaintAll();
        Repaint();

        Debug.Log("Path finished and saved as a prefab.");
    }

    private void CopySettings(Path source, DirtPath destination)
    {
        destination.points = (Vector3[])source.points.Clone();
        destination.width = source.width;
        destination.splineResolution = source.splineResolution;

        destination.widthSegments = source.widthSegments;
        destination.terrainLayer = source.terrainLayer;
        destination.terrainOffset = source.terrainOffset;
        destination.terrainRayHeight = source.terrainRayHeight;
        destination.terrainRayDistance = source.terrainRayDistance;

        destination.enableTextureBlending =
            source.enableTextureBlending;

        destination.edgeBlendWidth = source.edgeBlendWidth;
        destination.startFadeLength = source.startFadeLength;
        destination.endFadeLength = source.endFadeLength;

        destination.irregularEdges = source.irregularEdges;
        destination.edgeVariation = source.edgeVariation;
        destination.edgeNoiseScale = source.edgeNoiseScale;

        destination.pathMaterial = source.pathMaterial;
    }

    private bool SaveAsPrefab(GameObject finished)
    {
        const string prefabFolder = "Assets/Prefabs";
        const string meshFolder = "Assets/Prefabs/Meshes";

        if (!Directory.Exists(prefabFolder))
            Directory.CreateDirectory(prefabFolder);

        if (!Directory.Exists(meshFolder))
            Directory.CreateDirectory(meshFolder);

        AssetDatabase.Refresh();

        MeshFilter filter = finished.GetComponent<MeshFilter>();

        if (filter == null || filter.sharedMesh == null)
        {
            Debug.LogError("DirtPath has no mesh to save.");
            return false;
        }

        Mesh mesh = filter.sharedMesh;

        if (!AssetDatabase.Contains(mesh))
        {
            string meshPath = AssetDatabase.GenerateUniqueAssetPath(
                meshFolder + "/DirtPathMesh.asset");

            mesh.name = "DirtPathMesh";

            AssetDatabase.CreateAsset(mesh, meshPath);
            filter.sharedMesh = mesh;
        }

        string prefabPath = AssetDatabase.GenerateUniqueAssetPath(
            prefabFolder + "/DirtPath.prefab");

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(
            finished, prefabPath);

        if (prefab == null)
        {
            Debug.LogError("Unity could not save the prefab.");
            return false;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Saved prefab: " + prefabPath);

        return true;
    }
}
