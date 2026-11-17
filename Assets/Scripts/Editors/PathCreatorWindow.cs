
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class PathCreatorWindow : EditorWindow
{
    private Path previewPath;
    private GameObject previewObject;

    private bool isDrawing;

    private bool pathFoldout = true;
    private bool terrainFoldout;
    private bool appearanceFoldout = true;
    private bool materialFoldout = true;
    private bool pointsFoldout = true;

    private Vector2 scrollPosition;

    [MenuItem("Tools/Path Creator")]
    public static void Open()
    {
        PathCreatorWindow window =
            GetWindow<PathCreatorWindow>("Path Creator");

        window.minSize = new Vector2(320, 500);
    }

    private void OnEnable()
    {
        CreatePreview();

        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;

        CleanupPreview();
    }

    private void CreatePreview()
    {
        if (previewObject != null)
            return;

        previewObject = new GameObject("Path Creator Preview");

        previewObject.hideFlags = HideFlags.HideAndDontSave;

        previewPath = previewObject.AddComponent<Path>();

        // Detect all layers by default.
        previewPath.terrainLayer = ~0;
    }

    private void CleanupPreview()
    {
        if (previewObject == null)
            return;

        MeshFilter filter =
            previewObject.GetComponent<MeshFilter>();

        if (filter != null && filter.sharedMesh != null)
        {
            Mesh mesh = filter.sharedMesh;

            if (!AssetDatabase.Contains(mesh))
                DestroyImmediate(mesh);
        }

        DestroyImmediate(previewObject);

        previewObject = null;
        previewPath = null;
    }

    private void OnGUI()
    {
        if (previewPath == null)
            CreatePreview();

        scrollPosition = EditorGUILayout.BeginScrollView(
            scrollPosition);

        DrawHeader();

        EditorGUILayout.Space(10);

        DrawPathSettings();
        DrawTerrainSettings();
        DrawAppearanceSettings();
        DrawMaterialSettings();
        DrawPointsSettings();

        EditorGUILayout.Space(12);

        DrawActions();

        EditorGUILayout.EndScrollView();
    }

    private void DrawHeader()
    {
        EditorGUILayout.LabelField(
            "PATH CREATOR",
            EditorStyles.boldLabel);

        EditorGUILayout.LabelField(
            "Create terrain paths directly in the Scene View.",
            EditorStyles.miniLabel);

        EditorGUILayout.Space(5);

        EditorGUILayout.HelpBox(
            isDrawing
                ? "Drawing Mode Active - Click on terrain to add points."
                : "Enable Draw Path to start creating your path.",
            MessageType.Info);
    }

    private void DrawPathSettings()
    {
        pathFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(
            pathFoldout,
            "Path Settings");

        if (pathFoldout)
        {
            EditorGUI.indentLevel++;

            previewPath.width = EditorGUILayout.FloatField(
                "Path Width",
                previewPath.width);

            previewPath.splineResolution =
                EditorGUILayout.IntSlider(
                    "Spline Resolution",
                    previewPath.splineResolution,
                    2,
                    100);

            previewPath.widthSegments =
                EditorGUILayout.IntSlider(
                    "Width Segments",
                    previewPath.widthSegments,
                    2,
                    24);

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    private void DrawTerrainSettings()
    {
        terrainFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(
            terrainFoldout,
            "Terrain Settings");

        if (terrainFoldout)
        {
            EditorGUI.indentLevel++;

            previewPath.terrainLayer = LayerMaskField(
                "Terrain Layer",
                previewPath.terrainLayer);

            previewPath.terrainOffset =
                EditorGUILayout.FloatField(
                    "Terrain Offset",
                    previewPath.terrainOffset);

            previewPath.terrainRayHeight =
                EditorGUILayout.FloatField(
                    "Ray Height",
                    previewPath.terrainRayHeight);

            previewPath.terrainRayDistance =
                EditorGUILayout.FloatField(
                    "Ray Distance",
                    previewPath.terrainRayDistance);

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    private void DrawAppearanceSettings()
    {
        appearanceFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(
            appearanceFoldout,
            "Appearance");

        if (appearanceFoldout)
        {
            EditorGUI.indentLevel++;

            EditorGUILayout.LabelField(
                "Texture Blending",
                EditorStyles.boldLabel);

            previewPath.enableTextureBlending =
                EditorGUILayout.Toggle(
                    "Enable Blending",
                    previewPath.enableTextureBlending);

            if (previewPath.enableTextureBlending)
            {
                previewPath.edgeBlendWidth =
                    EditorGUILayout.FloatField(
                        "Edge Blend Width",
                        previewPath.edgeBlendWidth);

                previewPath.startFadeLength =
                    EditorGUILayout.FloatField(
                        "Start Fade",
                        previewPath.startFadeLength);

                previewPath.endFadeLength =
                    EditorGUILayout.FloatField(
                        "End Fade",
                        previewPath.endFadeLength);
            }

            EditorGUILayout.Space(8);

            EditorGUILayout.LabelField(
                "Natural Edges",
                EditorStyles.boldLabel);

            previewPath.irregularEdges =
                EditorGUILayout.Toggle(
                    "Irregular Edges",
                    previewPath.irregularEdges);

            if (previewPath.irregularEdges)
            {
                previewPath.edgeVariation =
                    EditorGUILayout.Slider(
                        "Edge Variation",
                        previewPath.edgeVariation,
                        0f,
                        1f);

                previewPath.edgeNoiseScale =
                    EditorGUILayout.FloatField(
                        "Noise Scale",
                        previewPath.edgeNoiseScale);
            }

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    private void DrawMaterialSettings()
    {
        materialFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(
            materialFoldout,
            "Material");

        if (materialFoldout)
        {
            EditorGUI.indentLevel++;

            previewPath.pathMaterial =
                (Material)EditorGUILayout.ObjectField(
                    "Path Material",
                    previewPath.pathMaterial,
                    typeof(Material),
                    false);

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    private void DrawPointsSettings()
    {
        pointsFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(
            pointsFoldout,
            $"Control Points ({previewPath.points.Length})");

        if (pointsFoldout)
        {
            EditorGUI.indentLevel++;

            for (int i = 0; i < previewPath.points.Length; i++)
            {
                EditorGUILayout.BeginHorizontal();

                previewPath.points[i] =
                    EditorGUILayout.Vector3Field(
                        "Point " + i,
                        previewPath.points[i]);

                if (GUILayout.Button(
                    "−",
                    GUILayout.Width(25)))
                {
                    RemovePoint(i);
                    GUIUtility.ExitGUI();
                }

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space(5);

            if (GUILayout.Button("Clear All Points"))
            {
                ClearPoints();
            }

            EditorGUI.indentLevel--;
        }

        EditorGUILayout.EndFoldoutHeaderGroup();
    }

    private void DrawActions()
    {
        EditorGUILayout.LabelField(
            "Path Actions",
            EditorStyles.boldLabel);

        EditorGUILayout.Space(5);

        GUI.backgroundColor = isDrawing
            ? new Color(0.85f, 0.55f, 0.3f)
            : new Color(0.35f, 0.75f, 0.45f);

        if (GUILayout.Button(
            isDrawing ? "Stop Drawing" : "Draw Path",
            GUILayout.Height(35)))
        {
            isDrawing = !isDrawing;

            SceneView.RepaintAll();
        }

        GUI.backgroundColor = Color.white;

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Generate Preview"))
        {
            GeneratePreview();
        }

        if (GUILayout.Button("Clear Points"))
        {
            ClearPoints();
        }

        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(5);

        GUI.backgroundColor = new Color(0.3f, 0.65f, 0.9f);

        if (GUILayout.Button(
            "Finish Path",
            GUILayout.Height(35)))
        {
            FinishPath();
        }

        GUI.backgroundColor = Color.white;
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (previewPath == null)
            return;

        DrawCurve();
        DrawPoints();

        if (isDrawing)
            HandleDrawing();
    }

    private void DrawCurve()
    {
        List<Vector3> centerline =
            previewPath.GetCenterlinePoints();

        if (centerline.Count < 2)
            return;

        Handles.color = Color.yellow;

        for (int i = 0; i < centerline.Count - 1; i++)
        {
            Vector3 a =
                previewPath.transform.TransformPoint(centerline[i]);

            Vector3 b =
                previewPath.transform.TransformPoint(centerline[i + 1]);

            Handles.DrawLine(a, b);
        }
    }

    // Draw blue points that can be moved freely in the Scene View.
    private void DrawPoints()
    {
        if (previewPath.points == null)
            return;

        for (int i = 0; i < previewPath.points.Length; i++)
        {
            Vector3 worldPoint =
                previewPath.transform.TransformPoint(
                    previewPath.points[i]);

            float size =
                HandleUtility.GetHandleSize(worldPoint) * 0.12f;

            Handles.color = Color.cyan;

            EditorGUI.BeginChangeCheck();

            Vector3 newPosition = Handles.FreeMoveHandle(
                worldPoint,
                size,
                Vector3.zero,
                Handles.SphereHandleCap);

            Handles.Label(
                worldPoint + Vector3.up * size * 1.5f,
                "Point " + i);

            if (EditorGUI.EndChangeCheck())
            {
                previewPath.points[i] =
                    previewPath.transform.InverseTransformPoint(
                        newPosition);

                GeneratePreview();
            }
        }
    }

    private void HandleDrawing()
    {
        Event e = Event.current;

        if (e.type == EventType.Layout)
        {
            HandleUtility.AddDefaultControl(
                GUIUtility.GetControlID(FocusType.Passive));
        }

        if (e.type != EventType.MouseDown ||
            e.button != 0 ||
            e.alt)
            return;

        Ray ray =
            HandleUtility.GUIPointToWorldRay(e.mousePosition);

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            Mathf.Infinity,
            previewPath.terrainLayer,
            QueryTriggerInteraction.Ignore))
        {
            AddPoint(hit.point);
            e.Use();
        }
    }

    private void AddPoint(Vector3 worldPoint)
    {
        Vector3 localPoint =
            previewPath.transform.InverseTransformPoint(worldPoint);

        List<Vector3> points =
            new List<Vector3>(previewPath.points);

        points.Add(localPoint);

        previewPath.points = points.ToArray();

        GeneratePreview();
        Repaint();
    }

    private void RemovePoint(int index)
    {
        List<Vector3> points =
            new List<Vector3>(previewPath.points);

        points.RemoveAt(index);

        previewPath.points = points.ToArray();

        GeneratePreview();
        SceneView.RepaintAll();
    }

    private void ClearPoints()
    {
        previewPath.points = new Vector3[0];

        GeneratePreview();

        SceneView.RepaintAll();
        Repaint();
    }

    private void GeneratePreview()
    {
        if (previewPath == null)
            return;

        previewPath.GenerateMesh();

        SceneView.RepaintAll();
    }

    private void FinishPath()
    {
        if (previewPath.points == null ||
            previewPath.points.Length < 2)
        {
            EditorUtility.DisplayDialog(
                "Cannot Finish Path",
                "Add at least 2 path points first.",
                "OK");

            return;
        }

        GeneratePreview();

        GameObject finished =
            new GameObject("DirtPath");

        DirtPath dirtPath =
            finished.AddComponent<DirtPath>();

        CopySettings(previewPath, dirtPath);

        MeshRenderer sourceRenderer =
            previewObject.GetComponent<MeshRenderer>();

        MeshRenderer destinationRenderer =
            finished.GetComponent<MeshRenderer>();

        if (sourceRenderer != null)
        {
            destinationRenderer.sharedMaterials =
                sourceRenderer.sharedMaterials;
        }

        dirtPath.GenerateMesh();

        MeshFilter filter =
            finished.GetComponent<MeshFilter>();

        if (filter == null || filter.sharedMesh == null)
        {
            DestroyImmediate(finished);

            Debug.LogError("Path mesh generation failed.");
            return;
        }

        if (!SaveAsPrefab(finished))
        {
            Undo.RegisterCreatedObjectUndo(
                finished,
                "Create Dirt Path");

            Selection.activeGameObject = finished;

            Debug.LogError(
                "Prefab saving failed. Scene object was kept.");

            return;
        }

        Undo.RegisterCreatedObjectUndo(
            finished,
            "Create Dirt Path");

        Selection.activeGameObject = finished;

        ClearPoints();

        isDrawing = false;

        SceneView.RepaintAll();

        Debug.Log("Path created and saved successfully.");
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

        MeshFilter filter =
            finished.GetComponent<MeshFilter>();

        if (filter == null || filter.sharedMesh == null)
            return false;

        Mesh mesh = filter.sharedMesh;

        if (!AssetDatabase.Contains(mesh))
        {
            string meshPath =
                AssetDatabase.GenerateUniqueAssetPath(
                    meshFolder + "/DirtPathMesh.asset");

            mesh.name = "DirtPathMesh";

            AssetDatabase.CreateAsset(mesh, meshPath);

            filter.sharedMesh = mesh;
        }

        string prefabPath =
            AssetDatabase.GenerateUniqueAssetPath(
                prefabFolder + "/DirtPath.prefab");

        GameObject prefab =
            PrefabUtility.SaveAsPrefabAsset(
                finished,
                prefabPath);

        if (prefab == null)
            return false;

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Saved prefab: " + prefabPath);

        return true;
    }

    private static LayerMask LayerMaskField(
        string label,
        LayerMask selected)
    {
        List<string> names = new List<string>();
        List<int> numbers = new List<int>();

        for (int i = 0; i < 32; i++)
        {
            string name = LayerMask.LayerToName(i);

            if (!string.IsNullOrEmpty(name))
            {
                names.Add(name);
                numbers.Add(i);
            }
        }

        int maskWithoutEmpty = 0;

        for (int i = 0; i < numbers.Count; i++)
        {
            if ((selected.value & (1 << numbers[i])) != 0)
                maskWithoutEmpty |= 1 << i;
        }

        maskWithoutEmpty = EditorGUILayout.MaskField(
            label,
            maskWithoutEmpty,
            names.ToArray());

        int mask = 0;

        for (int i = 0; i < numbers.Count; i++)
        {
            if ((maskWithoutEmpty & (1 << i)) != 0)
                mask |= 1 << numbers[i];
        }

        selected.value = mask;

        return selected;
    }
}
