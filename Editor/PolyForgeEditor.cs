/*************************************************************************
* 
* @file [PolyForgeEditor.cs]
*
* @description A simple and easy to use unity editor tool to combine multiple
* meshes into a single mesh.
* 
* @copyright (c) 2026
* @author (Saad Zia Khan ~ OrbitWorks STUDIOS)
*
***************************************************************************/
using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using System.Reflection;

namespace OrbitWorksSTUDIOS.PolyForge
{
    public class PolyForgeEditor : EditorWindow
    {
        public class WindowPreferences
        {
            private PolyForgeEditor _polyforgeEditor;

            public WindowPreferences(PolyForgeEditor polyforgeEditor)
            {
                _polyforgeEditor = polyforgeEditor;
            }

            public void SavePreferences()
            {
                EditorPrefs.SetString("MeshName", _polyforgeEditor._meshName);

                EditorPrefs.SetString(
                    "MeshMaterial",
                    _polyforgeEditor._meshMaterial
                        ? AssetDatabase.GetAssetPath(_polyforgeEditor._meshMaterial)
                        : ""
                );

                EditorPrefs.SetString("MeshPath", _polyforgeEditor.meshPath);


                EditorPrefs.SetBool("DisableOriginals", _polyforgeEditor._disableOriginals);
                EditorPrefs.SetBool("GeneratePrefab", _polyforgeEditor._generatePrefab);
                EditorPrefs.SetBool("GenerateFBX", _polyforgeEditor._generateFBX);
                EditorPrefs.SetBool("EmbedTextures", _polyforgeEditor._embedTextures);
                EditorPrefs.SetBool("FlipNormals", _polyforgeEditor._flipNormals);
                EditorPrefs.SetBool("RecalculateNormals", _polyforgeEditor._recalculateNormals);
                EditorPrefs.SetBool("RecalculateTangents", _polyforgeEditor._recalculateTangents);
                EditorPrefs.SetBool("GenerateLightmapUVs", _polyforgeEditor._generateLightmapUVs);


                EditorPrefs.SetString("PrefabPath", _polyforgeEditor.prefabPath);
                EditorPrefs.SetString("FBXPath", _polyforgeEditor.fbxPath);


                EditorPrefs.SetInt("FBXFormat", (int)_polyforgeEditor._fbxFormat);
                EditorPrefs.SetInt("VertexLimitBit", (int)_polyforgeEditor._vertexLimitBit);
                EditorPrefs.SetInt("MaterialType", (int)_polyforgeEditor._materialType);
                EditorPrefs.SetInt("ColliderType", (int)_polyforgeEditor._colliderType);
                EditorPrefs.SetInt("PivotPosition", (int)_polyforgeEditor._pivotPosition);
            }
            public void LoadPreferences()
            {
                _polyforgeEditor._meshName =
                    EditorPrefs.HasKey("MeshName")
                        ? EditorPrefs.GetString("MeshName")
                        : _polyforgeEditor._meshName;


                _polyforgeEditor._meshMaterial =
                    EditorPrefs.HasKey("MeshMaterial") &&
                    !string.IsNullOrEmpty(EditorPrefs.GetString("MeshMaterial"))
                        ? AssetDatabase.LoadAssetAtPath<Material>(
                            EditorPrefs.GetString("MeshMaterial")
                        )
                        : _polyforgeEditor._meshMaterial;


                _polyforgeEditor.meshPath =
                    EditorPrefs.HasKey("MeshPath")
                        ? EditorPrefs.GetString("MeshPath")
                        : _polyforgeEditor.meshPath;


                _polyforgeEditor._disableOriginals =
                    EditorPrefs.HasKey("DisableOriginals")
                        ? EditorPrefs.GetBool("DisableOriginals")
                        : _polyforgeEditor._disableOriginals;

                _polyforgeEditor._generatePrefab =
                    EditorPrefs.HasKey("GeneratePrefab")
                        ? EditorPrefs.GetBool("GeneratePrefab")
                        : _polyforgeEditor._generatePrefab;

                _polyforgeEditor._generateFBX =
                    EditorPrefs.HasKey("GenerateFBX")
                        ? EditorPrefs.GetBool("GenerateFBX")
                        : _polyforgeEditor._generateFBX;

                _polyforgeEditor._embedTextures =
                    EditorPrefs.HasKey("EmbedTextures")
                        ? EditorPrefs.GetBool("EmbedTextures")
                        : true;

                _polyforgeEditor._flipNormals =
                    EditorPrefs.HasKey("FlipNormals")
                        ? EditorPrefs.GetBool("FlipNormals")
                        : _polyforgeEditor._flipNormals;

                _polyforgeEditor._recalculateNormals =
                    EditorPrefs.HasKey("RecalculateNormals")
                        ? EditorPrefs.GetBool("RecalculateNormals")
                        : _polyforgeEditor._recalculateNormals;

                _polyforgeEditor._recalculateTangents =
                    EditorPrefs.HasKey("RecalculateTangents")
                        ? EditorPrefs.GetBool("RecalculateTangents")
                        : _polyforgeEditor._recalculateTangents;

                _polyforgeEditor._generateLightmapUVs =
                    EditorPrefs.HasKey("GenerateLightmapUVs")
                        ? EditorPrefs.GetBool("GenerateLightmapUVs")
                        : _polyforgeEditor._generateLightmapUVs;


                _polyforgeEditor.prefabPath =
                    EditorPrefs.HasKey("PrefabPath")
                        ? EditorPrefs.GetString("PrefabPath")
                        : _polyforgeEditor.prefabPath;

                _polyforgeEditor.fbxPath =
                    EditorPrefs.HasKey("FBXPath")
                        ? EditorPrefs.GetString("FBXPath")
                        : _polyforgeEditor.fbxPath;


                _polyforgeEditor._fbxFormat =
                    EditorPrefs.HasKey("FBXFormat")
                        ? (FbxFormat)EditorPrefs.GetInt("FBXFormat")
                        : FbxFormat.Binary;

                _polyforgeEditor._vertexLimitBit =
                    EditorPrefs.HasKey("VertexLimitBit")
                        ? (VertexLimitBit)EditorPrefs.GetInt("VertexLimitBit")
                        : _polyforgeEditor._vertexLimitBit;

                _polyforgeEditor._materialType =
                    EditorPrefs.HasKey("MaterialType")
                        ? (MaterialType)EditorPrefs.GetInt("MaterialType")
                        : _polyforgeEditor._materialType;

                _polyforgeEditor._colliderType =
                    EditorPrefs.HasKey("ColliderType")
                        ? (ColliderType)EditorPrefs.GetInt("ColliderType")
                        : _polyforgeEditor._colliderType;

                _polyforgeEditor._pivotPosition =
                    EditorPrefs.HasKey("PivotPosition")
                        ? (PivotPosition)EditorPrefs.GetInt("PivotPosition")
                        : _polyforgeEditor._pivotPosition;
            }

            public void ResetFields()
            {
                _polyforgeEditor._selectedSourceIndex = -1;

                _meshes = null;
                _polyforgeEditor._pivotObject = null;
                _polyforgeEditor._meshMaterial = null;

                _polyforgeEditor._meshName = "Combined Mesh";

                _polyforgeEditor._disableOriginals = true;
                _polyforgeEditor._generatePrefab = false;
                _polyforgeEditor._generateFBX = false;
                _polyforgeEditor._isCombining = false;
                _polyforgeEditor._flipNormals = false;
                _polyforgeEditor._recalculateNormals = false;
                _polyforgeEditor._recalculateTangents = false;
                _polyforgeEditor._generateLightmapUVs = false;

                _polyforgeEditor._vertexLimitBit = VertexLimitBit._16Bit;
                _polyforgeEditor._materialType = MaterialType.Single;
                _polyforgeEditor._colliderType = ColliderType.None;
                _polyforgeEditor._pivotPosition = PivotPosition.Default;

                _polyforgeEditor.prefabPath = "Assets/Prefabs/";
                _polyforgeEditor.meshPath = "Assets/Meshes/";
                _polyforgeEditor.fbxPath = "Assets/FBX/";

                SavePreferences();
            }
        }

        public class WindowInterface
        {
            private PolyForgeEditor _polyforgeEditor;

            public WindowInterface(PolyForgeEditor polyforgeEditor)
            {
                _polyforgeEditor = polyforgeEditor;
            }

            public void DrawDisableOriginalsField()
            {
                bool disable = EditorGUILayout.Toggle(
                    new GUIContent("Disable Originals", "Disable original objects after combining"),
                    _polyforgeEditor._disableOriginals
                );

                if (disable != _polyforgeEditor._disableOriginals)
                {
                    _polyforgeEditor._disableOriginals = disable;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }
            public void DrawGeneratePrefabField()
            {
                bool generate = EditorGUILayout.Toggle(
                    new GUIContent("Generate Prefab", "Generate a prefab for the combined mesh"),
                    _polyforgeEditor._generatePrefab
                );

                if (generate != _polyforgeEditor._generatePrefab)
                {
                    _polyforgeEditor._generatePrefab = generate;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }
            public void DrawGenerateFBXField()
            {
                bool hasFBX = _polyforgeEditor.helpers.HasFBXExporter();

                EditorGUI.BeginDisabledGroup(!hasFBX);

                bool generate = EditorGUILayout.Toggle(
                    new GUIContent("Generate FBX", hasFBX ? "Generate an FBX for the combined mesh" : "FBX Exporter package is not installed"),
                    _polyforgeEditor._generateFBX
                );

                if (_polyforgeEditor._generateFBX)
                {
                    EditorGUI.indentLevel++;

                    _polyforgeEditor._embedTextures = EditorGUILayout.Toggle(
                        new GUIContent("Embed Textures", "Embeds textures inside the FBX file"),
                        _polyforgeEditor._embedTextures
                    );

                    _polyforgeEditor._fbxFormat = (FbxFormat)EditorGUILayout.EnumPopup(
                        new GUIContent("FBX Format", "ASCII = readable, Binary = optimized"),
                        _polyforgeEditor._fbxFormat
                    );

                    EditorGUI.indentLevel--;
                }

                if (!hasFBX)
                {
                    _polyforgeEditor._generateFBX = false;
                }
                else if (generate != _polyforgeEditor._generateFBX)
                {
                    _polyforgeEditor._generateFBX = generate;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }

                EditorGUI.EndDisabledGroup();

                if (!hasFBX)
                {
                    EditorGUILayout.HelpBox("FBX Exporter package is not installed. Install it from Package Manager to enable FBX export.", MessageType.Info);
                }
            }
            public void DrawFlipNormalsField()
            {
                bool flipNormals = EditorGUILayout.Toggle(
                    new GUIContent("Flip Normals", "Enables a toggle on each source mesh; selecting it inverts the normals of that specific mesh"),
                    _polyforgeEditor._flipNormals
                );

                if (flipNormals != _polyforgeEditor._flipNormals)
                {
                    _polyforgeEditor._flipNormals = flipNormals;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }
            public void DrawRecalculateNormalsField()
            {
                bool recalcNormals = EditorGUILayout.Toggle(
                    new GUIContent("Recalculate Normals", "Recalculate normals for combined mesh"),
                    _polyforgeEditor._recalculateNormals
                );

                if (recalcNormals != _polyforgeEditor._recalculateNormals)
                {
                    _polyforgeEditor._recalculateNormals = recalcNormals;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }
            public void DrawRecalculateTangentsField()
            {
                bool recalcTangents = EditorGUILayout.Toggle(
                    new GUIContent("Recalculate Tangents", "Recalculate tangents for the combined mesh"),
                    _polyforgeEditor._recalculateTangents
                );

                if (recalcTangents != _polyforgeEditor._recalculateTangents)
                {
                    _polyforgeEditor._recalculateTangents = recalcTangents;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }
            public void DrawGenerateLightmapUVsField()
            {
                bool generateLightmapUVs = EditorGUILayout.Toggle(
                    new GUIContent("Generate Lightmap UV", "Generate UVs for lightmapping"),
                    _polyforgeEditor._generateLightmapUVs
                );

                if (generateLightmapUVs != _polyforgeEditor._generateLightmapUVs)
                {
                    _polyforgeEditor._generateLightmapUVs = generateLightmapUVs;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }


            public void DrawNameField()
            {
                string meshName = EditorGUILayout.TextField(
                    new GUIContent("Name", "Name of the mesh"),
                    _polyforgeEditor._meshName
                );

                if (string.IsNullOrWhiteSpace(meshName))
                {
                    meshName = "Combined Mesh";
                }

                if (meshName != _polyforgeEditor._meshName)
                {
                    _polyforgeEditor._meshName = meshName;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }
            public void DrawMaterialField()
            {
                if (_polyforgeEditor._materialType != MaterialType.Single)
                {
                    return;
                }

                EditorGUI.indentLevel++;

                Material material = (Material)EditorGUILayout.ObjectField(
                    new GUIContent("Material", "Material for the combined mesh"),
                    _polyforgeEditor._meshMaterial,
                    typeof(Material),
                    false
                );

                if (material != _polyforgeEditor._meshMaterial)
                {
                    _polyforgeEditor._meshMaterial = material;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }

                EditorGUI.indentLevel--;
            }
            public void DrawPivotPositionObjectField()
            {
                if (_polyforgeEditor._pivotPosition == PivotPosition.GameObject)
                {
                    EditorGUI.indentLevel++;

                    _polyforgeEditor._pivotObject = (Transform)EditorGUILayout.ObjectField(
                        new GUIContent("Pivot Object", "Select the GameObject to use as pivot"),
                        _polyforgeEditor._pivotObject,
                        typeof(Transform),
                        true
                    );

                    EditorGUI.indentLevel--;
                }
            }


            public void DrawPrefabPathField()
            {
                if (!_polyforgeEditor._generatePrefab)
                {
                    return;
                }

                EditorGUI.indentLevel++;

                GUILayout.BeginHorizontal();

                string path = EditorGUILayout.TextField(
                    new GUIContent("Prefab Location", "Path to save the prefab"),
                    _polyforgeEditor.prefabPath
                );

                if (path != _polyforgeEditor.prefabPath)
                {
                    if (!path.StartsWith("Assets/"))
                    {
                        Debug.LogWarning($"PolyForge: Invalid Prefab Path '{path}'. Resetting to default.");
                        path = "Assets/Prefabs/";
                    }

                    _polyforgeEditor.prefabPath = path;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }

                if (GUILayout.Button("Browse", GUILayout.Width(70)))
                {
                    string selectedPath = EditorUtility.SaveFolderPanel(
                        "Select Prefab Folder",
                        _polyforgeEditor.prefabPath,
                        ""
                    );

                    if (!string.IsNullOrEmpty(selectedPath))
                    {
                        if (selectedPath.StartsWith(Application.dataPath))
                        {
                            selectedPath = "Assets" + selectedPath.Substring(Application.dataPath.Length);
                        }

                        if (!selectedPath.StartsWith("Assets/"))
                        {
                            Debug.LogWarning($"PolyForge: Invalid Prefab Path '{selectedPath}'. Resetting to default.");
                            selectedPath = "Assets/Prefabs/";
                        }

                        _polyforgeEditor.prefabPath = selectedPath;
                        GUI.FocusControl(null);
                        _polyforgeEditor.windowPreferences.SavePreferences();
                    }
                }

                GUILayout.EndHorizontal();

                EditorGUI.indentLevel--;
            }
            public void DrawFBXPathField()
            {
                if (!_polyforgeEditor._generateFBX)
                {
                    return;
                }

                EditorGUI.indentLevel++;

                GUILayout.BeginHorizontal();

                string path = EditorGUILayout.TextField(
                    new GUIContent("FBX Location", "Path to save the FBX"),
                    _polyforgeEditor.fbxPath
                );

                if (path != _polyforgeEditor.fbxPath)
                {
                    _polyforgeEditor.fbxPath = path;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }

                if (GUILayout.Button("Browse", GUILayout.Width(70)))
                {
                    string selectedPath = EditorUtility.SaveFolderPanel(
                        "Select FBX Folder",
                        _polyforgeEditor.fbxPath,
                        ""
                    );

                    if (!string.IsNullOrEmpty(selectedPath))
                    {
                        if (selectedPath.StartsWith(Application.dataPath))
                        {
                            selectedPath = "Assets" + selectedPath.Substring(Application.dataPath.Length);
                        }

                        _polyforgeEditor.fbxPath = selectedPath;
                        GUI.FocusControl(null);
                        _polyforgeEditor.windowPreferences.SavePreferences();
                    }
                }

                GUILayout.EndHorizontal();

                EditorGUI.indentLevel--;
            }
            public void DrawMeshPathField()
            {
                GUILayout.BeginHorizontal();

                string path = EditorGUILayout.TextField(
                    new GUIContent("Mesh Location", "Path to save the combined mesh"),
                    _polyforgeEditor.meshPath
                );

                if (path != _polyforgeEditor.meshPath)
                {
                    if (!path.StartsWith("Assets/"))
                    {
                        Debug.LogWarning($"PolyForge: Invalid Mesh Path '{path}'. Resetting to default.");
                        path = "Assets/Meshes/";
                    }

                    _polyforgeEditor.meshPath = path;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }

                if (GUILayout.Button("Browse", GUILayout.Width(70)))
                {
                    string selectedPath = EditorUtility.SaveFolderPanel(
                        "Select Mesh Folder",
                        _polyforgeEditor.meshPath,
                        ""
                    );

                    if (!string.IsNullOrEmpty(selectedPath))
                    {
                        if (selectedPath.StartsWith(Application.dataPath))
                        {
                            selectedPath = "Assets" + selectedPath.Substring(Application.dataPath.Length);
                        }

                        if (!selectedPath.StartsWith("Assets/"))
                        {
                            Debug.LogWarning($"PolyForge: Invalid Mesh Path '{selectedPath}'. Resetting to default.");
                            selectedPath = "Assets/Meshes/";
                        }

                        _polyforgeEditor.meshPath = selectedPath;
                        GUI.FocusControl(null);
                        _polyforgeEditor.windowPreferences.SavePreferences();
                    }
                }

                GUILayout.EndHorizontal();
            }

            public void DrawVertexLimitDropdown()
            {
                VertexLimitBit selected = (VertexLimitBit)EditorGUILayout.EnumPopup(
                    new GUIContent(
                        "Vertex Limit",
                        "16-bit: supports up to 65535 vertices.\n32-bit: supports more than 65535 vertices"
                    ),
                    _polyforgeEditor._vertexLimitBit
                );

                if (selected != _polyforgeEditor._vertexLimitBit)
                {
                    _polyforgeEditor._vertexLimitBit = selected;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }
            public void DrawMaterialTypeDropdown()
            {
                MaterialType selected = (MaterialType)EditorGUILayout.EnumPopup(
                    new GUIContent("Material Type", "Choose how meshes with materials are combined"),
                    _polyforgeEditor._materialType
                );

                if (selected != _polyforgeEditor._materialType)
                {
                    _polyforgeEditor._materialType = selected;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }
            public void DrawColliderTypeDropdown()
            {
                ColliderType selected = (ColliderType)EditorGUILayout.EnumPopup(
                    new GUIContent(
                        "Collider Type",
                        "None: No colliders.\nMeshCollider: Generate mesh collider.\nCopyColliders: Duplicate source colliders."
                    ),
                    _polyforgeEditor._colliderType
                );

                if (selected != _polyforgeEditor._colliderType)
                {
                    _polyforgeEditor._colliderType = selected;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }
            public void DrawPivotPositionDropdown()
            {
                PivotPosition selected = (PivotPosition)EditorGUILayout.EnumPopup(
                    new GUIContent(
                        "Pivot Position",
                        "Default: Sets pivot to the combined mesh’s center.\n" +
                        "World: Places pivot at world origin (0, 0, 0).\n" +
                        "GameObject: Uses the pivot of the selected GameObject.\n" +
                        "Source: Uses the pivot of the selected source mesh."
                    ),
                    _polyforgeEditor._pivotPosition
                );

                if (selected != _polyforgeEditor._pivotPosition)
                {
                    _polyforgeEditor._pivotPosition = selected;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }


            public void DrawMeshPreviewAreaField()
            {
                if (_meshes == null)
                {
                    _meshes = new GameObject[0];
                }

                if (_polyforgeEditor._pivotPosition == PivotPosition.SourceObject
                && _polyforgeEditor._selectedSourceIndex == -1 && _meshes.Length > 0)
                {
                    _polyforgeEditor._selectedSourceIndex = 0;
                }

                float padding = 12;
                float spacing = 12;
                float topOffset = 20;
                float labelHeight = 18;
                float boxScale = .95f;
                float minHeight = 240;

                int columns = 4;

                Rect outerRect = GUILayoutUtility.GetRect(0, minHeight, GUILayout.ExpandWidth(true));
                GUI.Box(outerRect, GUIContent.none, EditorStyles.helpBox);

                DrawClearAllButton(outerRect);
                _polyforgeEditor.HandleMeshDragAndDrop(outerRect);

                if (_meshes == null || _meshes.Length == 0)
                {
                    GUIStyle style = new GUIStyle(GUI.skin.label)
                    {
                        alignment = TextAnchor.MiddleCenter,
                        fontSize = 14,
                        fontStyle = FontStyle.Normal,
                        normal = { textColor = Color.gray }
                    };

                    GUI.Label(outerRect, "Drag & Drop GameObjects Here", style);

                    return;
                }

                Rect scrollRect = new Rect
                (
                    outerRect.x + padding,
                    outerRect.y + padding,
                    outerRect.width - padding * 2,
                    outerRect.height - padding * 2.15f - topOffset
                );

                float contentWidth = scrollRect.width;
                float boxSize = ((contentWidth - spacing * (columns - 1)) / columns) * boxScale;
                float actualContentWidth = columns * boxSize + (columns - 1) * spacing;

                int count = _meshes.Length;
                int rows = Mathf.CeilToInt(count / (float)columns);

                float rowHeight = boxSize + labelHeight + spacing;
                float contentHeight = rows * rowHeight;

                Rect viewRect = new Rect(0, 0, actualContentWidth, contentHeight);

                _polyforgeEditor._meshScroll = GUI.BeginScrollView
                (
                    scrollRect,
                    _polyforgeEditor._meshScroll,
                    viewRect,
                    false,
                    true
                );

                for (int i = 0; i < count; i++)
                {
                    if (_meshes[i] == null)
                    {
                        continue;
                    }

                    int column = i % columns;
                    int row = i / columns;

                    float x = column * (boxSize + spacing);
                    float y = row * rowHeight;

                    Rect boxRect = new Rect(x, y, boxSize, boxSize);
                    Rect labelRect = new Rect(x, y + boxSize + 5, boxSize, labelHeight);

                    DrawMeshPreview(boxRect, _meshes[i]);

                    GUIStyle dragLabelStyle = new GUIStyle(EditorStyles.centeredGreyMiniLabel)
                    {
                        fontSize = 12,
                        normal = { textColor = new Color(0.7f, 0.7f, 0.7f) },
                        alignment = TextAnchor.MiddleCenter
                    };

                    GUI.Label
                    (
                        labelRect,
                        _meshes[i].name,
                        dragLabelStyle
                    );

                    RemoveMeshButton(boxRect, ref i, ref count);

                    bool pivotVisible = _polyforgeEditor._pivotPosition == PivotPosition.SourceObject;

                    if (pivotVisible)
                    {
                        SelectMeshPivotButton(boxRect, i);
                    }

                    float buttonSize = 16f;
                    float spacingBetweenButtons = 4f;

                    float baseX = boxRect.xMin + 4;
                    float baseY = boxRect.yMax - 20;

                    float flipButtonX = pivotVisible ? baseX + buttonSize + spacingBetweenButtons : baseX;

                    SelectFlipNormalsButton(new Rect
                    (
                        flipButtonX,
                        baseY,
                        16,
                        16
                    ), i);
                }

                GUI.EndScrollView();
            }
            public void DrawMeshPreview(Rect rect, GameObject gameObject)
            {
                GUI.Box(rect, GUIContent.none);

                if (!gameObject)
                {
                    return;
                }

                Texture preview = null;

                MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();

                if (meshFilter && meshFilter.sharedMesh)
                {
                    preview = AssetPreview.GetAssetPreview(meshFilter.sharedMesh);
                }

                if (!preview)
                {
                    preview = AssetPreview.GetMiniThumbnail(gameObject);
                }

                if (preview)
                {
                    GUI.DrawTexture(rect, preview, ScaleMode.ScaleToFit, true);
                }
            }


            public void RemoveMeshButton(Rect boxRect, ref int i, ref int count)
            {
                Rect rect = new Rect(boxRect.xMax - 20, boxRect.yMax - 20, 16, 16);
                Color previousColor = GUI.color;

                bool enabled = !_polyforgeEditor._isCombining;

                GUI.enabled = enabled;
                GUI.color = enabled ? Color.red : Color.gray;

                if (GUI.Button(rect, "✕") && enabled)
                {
                    List<GameObject> meshList = new List<GameObject>(_meshes);

                    GameObject removedMesh = meshList[i];

                    meshList.RemoveAt(i);
                    _meshes = meshList.ToArray();

                    if (_polyforgeEditor._flipNormalsObjects.Contains(removedMesh))
                    {
                        _polyforgeEditor._flipNormalsObjects.Remove(removedMesh);
                    }

                    i--;
                    count--;
                }

                GUI.color = previousColor;
                GUI.enabled = true;
            }
            public void SelectMeshPivotButton(Rect boxRect, int i)
            {
                Rect rect = new Rect
                (
                    boxRect.xMin + 4,
                    boxRect.yMax - 20,
                    16,
                    16
                );

                Color previousColor = GUI.color;

                bool isSelected = _polyforgeEditor._selectedSourceIndex == i;

                GUI.enabled = true;
                GUI.color = isSelected ? new Color(0.4f, 0.8f, 1f) : Color.lightGray;

                if (GUI.Button(rect, "●"))
                {
                    _polyforgeEditor._selectedSourceIndex = i;
                }

                GUI.color = previousColor;
                GUI.enabled = true;
            }
            public void SelectFlipNormalsButton(Rect rect, int i)
            {
                if (!_polyforgeEditor._flipNormals)
                {
                    return;
                }

                if (_meshes == null || i < 0 || i >= _meshes.Length)
                {
                    return;
                }

                GameObject gameObject = _meshes[i];
                if (!gameObject)
                {
                    return;
                }

                Color previousColor = GUI.color;

                bool isSelected = _polyforgeEditor._flipNormalsObjects.Contains(gameObject);

                GUI.enabled = true;
                GUI.color = isSelected ? Color.green : Color.lightGray;

                if (GUI.Button(rect, "~"))
                {
                    if (isSelected)
                    {
                        _polyforgeEditor._flipNormalsObjects.Remove(gameObject);
                    }
                    else
                    {
                        _polyforgeEditor._flipNormalsObjects.Add(gameObject);
                    }
                }

                GUI.color = previousColor;
                GUI.enabled = true;
            }


            public void DrawClearAllButton(Rect outerRect)
            {
                float buttonHeight = 22;
                float padding = 6;

                Rect rect = new Rect
                (
                    outerRect.x + padding,
                    outerRect.yMax - buttonHeight - padding,
                    outerRect.width - padding * 2,
                    buttonHeight
                );

                Color previousColor = GUI.color;

                bool hasMeshes = _meshes != null && _meshes.Length > 0;

                GUI.enabled = hasMeshes && !_polyforgeEditor._isCombining;
                GUI.color = GUI.enabled ? Color.red : Color.gray;

                if (GUI.Button(rect, "Clear All"))
                {
                    _meshes = new GameObject[0];
                    _polyforgeEditor._flipNormalsObjects.Clear();
                }

                GUI.color = previousColor;
                GUI.enabled = true;
            }
            public void DrawControlButtons()
            {
                GUIStyle buttonStyle = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 16,
                    fontStyle = FontStyle.Bold
                };

                bool canCombine = _meshes != null;
                float spacing = 2;

                GUILayout.BeginVertical();
                GUILayout.BeginHorizontal();

                EditorGUI.BeginDisabledGroup(!canCombine);
                if (GUILayout.Button("Forge", buttonStyle, GUILayout.Height(42)))
                {
                    _polyforgeEditor._isCombining = true;

                    _polyforgeEditor.CombineMesh();
                }

                EditorGUI.EndDisabledGroup();

                GUILayout.Space(spacing);

                if (GUILayout.Button("Reset", buttonStyle, GUILayout.Height(42), GUILayout.Width(150)))
                {
                    _polyforgeEditor.windowPreferences.ResetFields();
                }

                GUILayout.EndHorizontal();

                GUILayout.EndVertical();

                if (_polyforgeEditor._isCombining)
                {
                    _polyforgeEditor.Repaint();
                }
            }

        }

        public class Helpers
        {
            private PolyForgeEditor _polyforgeEditor;

            public Helpers(PolyForgeEditor polyforgeEditor)
            {
                _polyforgeEditor = polyforgeEditor;
            }



            public void AddMeshObjects(GameObject gameObject, List<GameObject> list)
            {
                if (gameObject.GetComponent<MeshFilter>() && !list.Contains(gameObject))
                {
                    list.Add(gameObject);
                }

                foreach (Transform child in gameObject.transform)
                {
                    AddMeshObjects(child.gameObject, list);
                }
            }

            public void DisableGameObjects()
            {
                if (!_polyforgeEditor._disableOriginals || _meshes == null)
                {
                    return;
                }

                for (int i = 0; i < _meshes.Length; i++)
                {
                    if (_meshes[i])
                    {
                        _meshes[i].SetActive(false);
                    }
                }
            }

            public string GetUniqueObjectName(string name, string meshPath, string prefabPath, string fbxPath)
            {
                string unique = name;
                int counter = 1;

                while (AssetExists(unique, meshPath, prefabPath, fbxPath))
                {
                    unique = $"{name} - {counter:00}";
                    counter++;
                }

                return unique;
            }
            public GameObject CreateGameObject(string name)
            {
                GameObject gameObject = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider));

                return gameObject;
            }


            private bool AssetExists(string name, string meshPath, string prefabPath, string fbxPath)
            {
                string meshAssetPath = Path.Combine(meshPath, name + ".asset");
                string prefabAssetPath = Path.Combine(prefabPath, name + ".prefab");
                string fbxAssetPath = Path.Combine(fbxPath, name + ".fbx");

                return File.Exists(meshAssetPath) || File.Exists(prefabAssetPath) || File.Exists(fbxAssetPath);
            }
            public string GetUniqueAssetPath(string baseName, string folderPath, string extension)
            {
                string path = Path.Combine(folderPath, baseName + extension).Replace("\\", "/");
                int counter = 1;

                while (File.Exists(path))
                {
                    path = Path.Combine(folderPath, $"{baseName} - {counter:00}{extension}").Replace("\\", "/");
                    counter++;
                }

                return path;
            }


            public void SetMaterial(MeshRenderer meshRenderer)
            {
                if (_polyforgeEditor._meshMaterial)
                {
                    meshRenderer.material = _polyforgeEditor._meshMaterial;
                }
            }
            public void CopyCollider(Collider original, GameObject target)
            {
                Collider collider = (Collider)target.AddComponent(original.GetType());

                EditorUtility.CopySerialized(original, collider);
            }


            public Vector3 CalculateDefaultPivot(Vector3[] vertices, int[] triangles)
            {
                float totalArea = 0f;
                Vector3 center = Vector3.zero;

                for (int i = 0; i < triangles.Length; i += 3)
                {
                    Vector3 triangleFirstVertex = vertices[triangles[i]];
                    Vector3 triangleSecondVertex = vertices[triangles[i + 1]];
                    Vector3 triangleThirdVertex = vertices[triangles[i + 2]];

                    float triangleArea = Vector3.Cross(triangleSecondVertex - triangleFirstVertex, triangleThirdVertex - triangleFirstVertex).magnitude * 0.5f;
                    Vector3 triangleCenter = (triangleFirstVertex + triangleSecondVertex + triangleThirdVertex) / 3f;

                    center += triangleCenter * triangleArea;
                    totalArea += triangleArea;
                }

                return center / totalArea;
            }
            public Vector3 CalculateWorldOriginPivot(Transform transform)
            {
                return transform.InverseTransformPoint(Vector3.zero);
            }
            public Vector3 CalculateGameObjectPivot(Transform transform, Transform pivot)
            {
                return transform.InverseTransformPoint(pivot.position);
            }
            public Vector3 CalculateSourceObjectPivot(Transform transform)
            {
                if (_meshes == null || _meshes.Length == 0)
                {
                    return Vector3.positiveInfinity;
                }

                if (_polyforgeEditor._selectedSourceIndex < 0 || _polyforgeEditor._selectedSourceIndex >= _meshes.Length)
                {
                    return Vector3.positiveInfinity;
                }

                GameObject sourceObject = _meshes[_polyforgeEditor._selectedSourceIndex];

                if (!sourceObject)
                {
                    return Vector3.positiveInfinity;
                }

                return transform.InverseTransformPoint(sourceObject.transform.position);
            }


            public string ValidFolder(string path, string defaultPath)
            {
                path = path.Replace("\\", "/");

                if (!path.StartsWith("Assets/"))
                {
                    path = defaultPath;
                }

                if (!path.EndsWith("/"))
                {
                    path += "/";
                }

                if (!AssetDatabase.IsValidFolder(path))
                {
                    string parent = "Assets";
                    string[] parts = path.Replace("Assets/", "").Split('/');

                    for (int i = 0; i < parts.Length; i++)
                    {
                        if (string.IsNullOrEmpty(parts[i]))
                        {
                            continue;
                        }

                        string current = parent + "/" + parts[i];

                        if (!AssetDatabase.IsValidFolder(current))
                        {
                            AssetDatabase.CreateFolder(parent, parts[i]);
                        }

                        parent = current;
                    }
                }

                return path;
            }

            public bool HasFBXExporter()
            {
                return Type.GetType("UnityEditor.Formats.Fbx.Exporter.ModelExporter, Unity.Formats.Fbx.Editor") != null;
            }

        }

        private enum FbxFormat
        {
            ASCII,
            Binary
        }
        private enum VertexLimitBit
        {
            _16Bit,
            _32Bit
        }
        private enum MaterialType
        {
            Single,
            Separate
        }
        private enum ColliderType
        {
            None,
            MeshCollider,
            CopyColliders
        }
        private enum PivotPosition
        {
            Default,
            WorldOrigin,
            GameObject,
            SourceObject
        }

        public WindowPreferences windowPreferences;
        public WindowInterface windowInterface;
        public Helpers helpers;

        private bool _disableOriginals, _generatePrefab, _generateFBX, _embedTextures, _flipNormals, _recalculateNormals, _recalculateTangents, _generateLightmapUVs;
        public string prefabPath, fbxPath, meshPath;

        private FbxFormat _fbxFormat = FbxFormat.Binary;
        private VertexLimitBit _vertexLimitBit;
        private MaterialType _materialType;
        private ColliderType _colliderType;
        private PivotPosition _pivotPosition;

        private string _meshName;
        private Material _meshMaterial;
        private Transform _pivotObject;
        private static GameObject[] _meshes;
        private List<GameObject> _flipNormalsObjects = new List<GameObject>();

        private bool _isCombining;
        private int _selectedSourceIndex = -1;
        private Vector2 _meshScroll;


        [MenuItem("OrbitWorks STUDIOS/PolyForge")]
        public static void Open()
        {
            PolyForgeEditor window = GetWindow<PolyForgeEditor>("PolyForge");
            window.minSize = new Vector2(600, 900);
            window.maxSize = new Vector2(600, 900);
        }

        private void OnEnable()
        {
            windowPreferences = new WindowPreferences(this);
            windowInterface = new WindowInterface(this);
            helpers = new Helpers(this);

            windowPreferences.LoadPreferences();
        }

        private void OnGUI()
        {
            GUILayout.Space(14);

            GUIStyle headerStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 20,
                fontStyle = FontStyle.Bold
            };

            float padding = 20f;

            GUILayout.Label("OPTIONS", headerStyle, GUILayout.ExpandWidth(true));
            GUILayout.Space(10);

            GUILayout.BeginHorizontal();
            GUILayout.Space(padding);
            GUILayout.BeginVertical();

            windowInterface.DrawDisableOriginalsField();

            GUILayout.Space(5);

            windowInterface.DrawGeneratePrefabField();
            windowInterface.DrawPrefabPathField();

            windowInterface.DrawGenerateFBXField();
            windowInterface.DrawFBXPathField();

            GUILayout.Space(5);

            windowInterface.DrawVertexLimitDropdown();

            GUILayout.Space(14);
            GUILayout.Label("CONFIGURATION", headerStyle, GUILayout.ExpandWidth(true));
            GUILayout.Space(10);

            windowInterface.DrawNameField();
            windowInterface.DrawMeshPathField();
            windowInterface.DrawMaterialTypeDropdown();
            windowInterface.DrawMaterialField();
            windowInterface.DrawColliderTypeDropdown();
            windowInterface.DrawPivotPositionDropdown();
            windowInterface.DrawPivotPositionObjectField();

            GUILayout.Space(14);
            GUILayout.Label("MODIFIERS", headerStyle, GUILayout.ExpandWidth(true));
            GUILayout.Space(10);

            windowInterface.DrawFlipNormalsField();
            windowInterface.DrawRecalculateNormalsField();
            windowInterface.DrawRecalculateTangentsField();
            windowInterface.DrawGenerateLightmapUVsField();

            GUILayout.Space(14);
            GUILayout.Label("SOURCE", headerStyle, GUILayout.ExpandWidth(true));
            GUILayout.Space(10);

            windowInterface.DrawMeshPreviewAreaField();

            GUILayout.Space(10);

            EditorGUI.BeginDisabledGroup(EditorApplication.isPlaying);
            windowInterface.DrawControlButtons();
            EditorGUI.EndDisabledGroup();

            GUILayout.EndVertical();
            GUILayout.Space(padding);
            GUILayout.EndHorizontal();
        }

        private void HandleMeshDragAndDrop(Rect dropArea)
        {
            Event _event = Event.current;

            if (!dropArea.Contains(_event.mousePosition))
            {
                return;
            }

            if (_event.type == EventType.DragUpdated || _event.type == EventType.DragPerform)
            {
                DragAndDrop.visualMode = DragAndDropVisualMode.Copy;

                if (_event.type == EventType.DragPerform)
                {
                    DragAndDrop.AcceptDrag();

                    List<GameObject> list = new List<GameObject>();

                    if (_meshes != null)
                    {
                        list.AddRange(_meshes);
                    }

                    foreach (UnityEngine.Object _object in DragAndDrop.objectReferences)
                    {
                        if (_object is GameObject gameObject)
                        {
                            helpers.AddMeshObjects(gameObject, list);
                        }
                    }

                    _meshes = list.ToArray();
                }

                _event.Use();
            }
        }

        public void CombineMesh()
        {
            GameObject combinedGameObject = null;

            try
            {
                if (_pivotPosition == PivotPosition.GameObject && _pivotObject == null)
                {
                    Debug.LogError("Mesh Combiner: Please assign a pivot object before combining.");
                    return;
                }

                if (_materialType == MaterialType.Single && !_meshMaterial)
                {
                    Debug.LogError("Mesh Combiner: Please assign a material in the window before combining.");
                    return;
                }

                string name = helpers.GetUniqueObjectName(_meshName, meshPath, prefabPath, fbxPath);
                combinedGameObject = helpers.CreateGameObject(name);

                MeshFilter combinedMeshFilter = combinedGameObject.GetComponent<MeshFilter>();
                MeshRenderer combinedMeshRenderer = combinedGameObject.GetComponent<MeshRenderer>();

                helpers.SetMaterial(combinedMeshRenderer);

                GenerateCombinedMesh(combinedMeshFilter);

                ChangeMeshPivot(combinedGameObject, (_pivotPosition == PivotPosition.GameObject && _pivotObject) ? _pivotObject.transform : null);
                CreateMeshAsset(combinedGameObject.GetComponent<MeshFilter>().sharedMesh);

                GenerateColliders(combinedGameObject);

                CreatePrefab(combinedGameObject, _generatePrefab);
                CreateFBX(combinedGameObject, _generateFBX);

                Debug.Log("Mesh combined successfully: " + combinedGameObject.name);
            }
            catch (Exception e)
            {
                Debug.LogError("MeshCombiner encountered a critical error: " + e);

                if (combinedGameObject)
                {
                    DestroyImmediate(combinedGameObject);
                }
            }
            finally
            {
                _isCombining = false;

                Repaint();
            }
        }
        private Mesh GenerateCombinedMesh(MeshFilter meshFilter)
        {
            Mesh combinedMesh = new Mesh
            {
                name = _meshName,
                indexFormat = _vertexLimitBit == VertexLimitBit._16Bit ? IndexFormat.UInt16 : IndexFormat.UInt32
            };

            if (_materialType == MaterialType.Single)
            {
                List<CombineInstance> combineInstances = new List<CombineInstance>();

                for (int meshIndex = 0; meshIndex < _meshes.Length; meshIndex++)
                {
                    MeshFilter[] meshFilters = _meshes[meshIndex].GetComponentsInChildren<MeshFilter>();

                    foreach (MeshFilter meshFilterItem in meshFilters)
                    {
                        if (!meshFilterItem || !meshFilterItem.sharedMesh)
                        {
                            continue;
                        }

                        Mesh currentMesh = meshFilterItem.sharedMesh;

                        if (_flipNormals && _flipNormalsObjects.Contains(meshFilterItem.gameObject))
                        {
                            currentMesh = FlipNormals(currentMesh);
                        }

                        CombineInstance combineInstance = new CombineInstance
                        {
                            mesh = currentMesh,
                            transform = meshFilterItem.transform.localToWorldMatrix
                        };

                        combineInstances.Add(combineInstance);
                    }
                }

                combinedMesh.CombineMeshes(combineInstances.ToArray(), true, true);
            }
            else
            {
                Dictionary<Material, List<CombineInstance>> materialGroupsDictionary = new Dictionary<Material, List<CombineInstance>>();

                for (int meshIndex = 0; meshIndex < _meshes.Length; meshIndex++)
                {
                    MeshFilter[] meshFilters = _meshes[meshIndex].GetComponentsInChildren<MeshFilter>();

                    foreach (MeshFilter meshFilterItem in meshFilters)
                    {
                        if (!meshFilterItem || !meshFilterItem.sharedMesh)
                        {
                            continue;
                        }

                        MeshRenderer meshRendererItem = meshFilterItem.GetComponent<MeshRenderer>();

                        if (!meshRendererItem)
                        {
                            continue;
                        }

                        Material[] sharedMaterials = meshRendererItem.sharedMaterials;

                        for (int subMeshIndex = 0; subMeshIndex < meshFilterItem.sharedMesh.subMeshCount; subMeshIndex++)
                        {
                            if (subMeshIndex >= sharedMaterials.Length)
                            {
                                continue;
                            }

                            Material material = sharedMaterials[subMeshIndex];

                            if (!material)
                            {
                                continue;
                            }

                            if (!materialGroupsDictionary.ContainsKey(material))
                            {
                                materialGroupsDictionary.Add(material, new List<CombineInstance>());
                            }

                            Mesh currentMesh = meshFilterItem.sharedMesh;

                            if (_flipNormals && _flipNormalsObjects.Contains(meshFilterItem.gameObject))
                            {
                                currentMesh = FlipNormals(currentMesh);
                            }

                            CombineInstance combineInstance = new CombineInstance
                            {
                                mesh = currentMesh,
                                subMeshIndex = subMeshIndex,
                                transform = meshFilterItem.transform.localToWorldMatrix
                            };

                            materialGroupsDictionary[material].Add(combineInstance);
                        }
                    }
                }

                List<CombineInstance> finalCombineInstances = new List<CombineInstance>();
                List<Material> materials = new List<Material>();

                foreach (KeyValuePair<Material, List<CombineInstance>> pair in materialGroupsDictionary)
                {
                    Mesh mesh = new Mesh
                    {
                        indexFormat = combinedMesh.indexFormat
                    };

                    mesh.CombineMeshes(pair.Value.ToArray(), true, true);

                    CombineInstance combineInstance = new CombineInstance
                    {
                        mesh = mesh,
                        transform = Matrix4x4.identity
                    };

                    finalCombineInstances.Add(combineInstance);
                    materials.Add(pair.Key);
                }

                combinedMesh.CombineMeshes(finalCombineInstances.ToArray(), false, false);
                meshFilter.GetComponent<MeshRenderer>().sharedMaterials = materials.ToArray();
            }

            meshFilter.sharedMesh = combinedMesh;

            RecalculateNormals(combinedMesh);
            RecalculateTangents(combinedMesh);
            GenerateLightmapUVs(combinedMesh);

            combinedMesh.RecalculateBounds();

            helpers.DisableGameObjects();

            return combinedMesh;
        }

        private void ChangeMeshPivot(GameObject target, Transform pivot)
        {
            MeshFilter meshFilter = target.GetComponent<MeshFilter>();

            if (!meshFilter || !meshFilter.sharedMesh)
            {
                return;
            }

            Mesh mesh = Instantiate(meshFilter.sharedMesh);
            mesh.name = meshFilter.sharedMesh.name;
            Vector3[] vertices = mesh.vertices;

            Transform transform = target.transform;
            Vector3 localPivot = Vector3.zero;

            switch (_pivotPosition)
            {
                case PivotPosition.Default:
                    localPivot = helpers.CalculateDefaultPivot(vertices, mesh.triangles);

                    break;

                case PivotPosition.WorldOrigin:
                    localPivot = helpers.CalculateWorldOriginPivot(transform);

                    break;

                case PivotPosition.GameObject:
                    if (!pivot)
                    {
                        return;
                    }

                    localPivot = helpers.CalculateGameObjectPivot(transform, pivot);

                    break;

                case PivotPosition.SourceObject:
                    localPivot = helpers.CalculateSourceObjectPivot(transform);

                    if (localPivot == Vector3.positiveInfinity)
                    {
                        return;
                    }

                    break;

                default:
                    return;
            }

            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] -= localPivot;
            }

            mesh.vertices = vertices;

            mesh.RecalculateBounds();

            meshFilter.sharedMesh = mesh;
            transform.position += transform.TransformVector(localPivot);
        }
        private void GenerateColliders(GameObject combinedMesh)
        {
            if (_colliderType == ColliderType.None)
            {
                return;
            }

            if (_colliderType == ColliderType.MeshCollider)
            {
                MeshCollider meshCollider = combinedMesh.GetComponent<MeshCollider>();
                MeshFilter meshFilter = combinedMesh.GetComponent<MeshFilter>();

                if (!meshCollider)
                {
                    meshCollider = combinedMesh.AddComponent<MeshCollider>();
                }

                if (meshFilter && meshFilter.sharedMesh)
                {
                    meshCollider.sharedMesh = meshFilter.sharedMesh;
                }
            }
            else
            {
                MeshCollider meshCollider = combinedMesh.GetComponent<MeshCollider>();

                if (meshCollider)
                {
                    DestroyImmediate(meshCollider);
                }

                foreach (GameObject mesh in _meshes)
                {
                    Collider[] colliders = mesh.GetComponentsInChildren<Collider>();

                    foreach (Collider collider in colliders)
                    {
                        GameObject colliderGameobject = new GameObject($"{mesh.name} - Collider");

                        colliderGameobject.transform.SetParent(combinedMesh.transform, true);
                        colliderGameobject.transform.position = collider.transform.position;
                        colliderGameobject.transform.rotation = collider.transform.rotation;
                        colliderGameobject.transform.localScale = collider.transform.lossyScale;

                        helpers.CopyCollider(collider, colliderGameobject);
                    }
                }
            }
        }

        private Mesh FlipNormals(Mesh mesh)
        {
            Mesh flippedMesh = Instantiate(mesh);

            Vector3[] normals = flippedMesh.normals;

            for (int i = 0; i < normals.Length; i++)
            {
                normals[i] = -normals[i];
            }

            flippedMesh.normals = normals;

            int[] triangles = flippedMesh.triangles;

            for (int i = 0; i < triangles.Length; i += 3)
            {
                int tempTriangle = triangles[i];

                triangles[i] = triangles[i + 1];
                triangles[i + 1] = tempTriangle;
            }

            flippedMesh.triangles = triangles;

            return flippedMesh;
        }
        private void RecalculateNormals(Mesh mesh)
        {
            if (!mesh || !_recalculateNormals)
            {
                return;
            }

            mesh.RecalculateNormals();
        }
        private void RecalculateTangents(Mesh mesh)
        {
            if (!mesh || !_recalculateTangents)
            {
                return;
            }

            mesh.RecalculateTangents();
        }
        private void GenerateLightmapUVs(Mesh mesh)
        {
            if (!mesh || !_generateLightmapUVs)
            {
                return;
            }

            if (mesh.uv == null || mesh.uv.Length == 0)
            {
                Debug.LogWarning($"Mesh '{mesh.name}' has no primary UVs. Cannot generate lightmap UVs.");
                return;
            }

            Unwrapping.GenerateSecondaryUVSet(mesh);
        }

        private void CreateMeshAsset(Mesh mesh)
        {
            if (!AssetDatabase.IsValidFolder(meshPath))
            {
                AssetDatabase.CreateFolder("Assets", "Meshes");
            }

            meshPath = helpers.ValidFolder(meshPath, "Assets/Meshes/");
            string assetPath = helpers.GetUniqueAssetPath
            (
                mesh.name,
                meshPath,
                ".asset"
            );

            AssetDatabase.CreateAsset(mesh, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        private void CreatePrefab(GameObject gameObject, bool generate)
        {
            if (!generate)
            {
                return;
            }

            if (!AssetDatabase.IsValidFolder(prefabPath))
            {
                AssetDatabase.CreateFolder("Assets", "Prefabs");
            }

            string folder = helpers.ValidFolder(prefabPath, "Assets/Prefabs/");
            prefabPath = folder;

            string path = folder + gameObject.name + ".prefab";

            GameObject prefab = PrefabUtility.SaveAsPrefabAssetAndConnect
            (
                gameObject,
                path,
                InteractionMode.UserAction
            );

            if (prefab)
            {
                MeshFilter prefabMeshFilter = prefab.GetComponent<MeshFilter>();

                if (prefabMeshFilter && gameObject.GetComponent<MeshFilter>())
                {
                    prefabMeshFilter.sharedMesh = gameObject.GetComponent<MeshFilter>().sharedMesh;
                }

                MeshRenderer prefabMeshRenderer = prefab.GetComponent<MeshRenderer>();
                MeshRenderer gameObjectMeshRenderer = gameObject.GetComponent<MeshRenderer>();

                if (prefabMeshRenderer && gameObjectMeshRenderer)
                {
                    prefabMeshRenderer.sharedMaterials = gameObjectMeshRenderer.sharedMaterials;
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }
        }
        private void CreateFBX(GameObject gameObject, bool generate)
        {
            if (!generate)
            {
                return;
            }

            if (!helpers.HasFBXExporter())
            {
                Debug.LogWarning("FBX Export skipped: FBX Exporter not installed.");
                return;
            }

            try
            {
                Type exporterType = Type.GetType(
                    "UnityEditor.Formats.Fbx.Exporter.ModelExporter, Unity.Formats.Fbx.Editor"
                );

                Type optionsType = Type.GetType(
                    "UnityEditor.Formats.Fbx.Exporter.ExportModelOptions, Unity.Formats.Fbx.Editor"
                );

                Type formatType = Type.GetType(
                    "UnityEditor.Formats.Fbx.Exporter.ExportFormat, Unity.Formats.Fbx.Editor"
                );

                if (exporterType == null || optionsType == null)
                {
                    Debug.LogWarning("FBX Exporter types not found.");
                    return;
                }

                object options = Activator.CreateInstance(optionsType);

                FieldInfo embedField = optionsType.GetField("EmbedTextures");
                FieldInfo formatField = optionsType.GetField("ExportFormat");

                if (embedField != null)
                {
                    embedField.SetValue(options, _embedTextures);
                }

                if (formatField != null && formatType != null)
                {
                    object formatValue = Enum.Parse(
                        formatType,
                        _fbxFormat == FbxFormat.Binary ? "Binary" : "ASCII"
                    );

                    formatField.SetValue(options, formatValue);
                }

                string folder = fbxPath.Replace("\\", "/");

                if (folder.StartsWith("Assets"))
                {
                    folder = Application.dataPath.Replace("Assets", "") + folder;
                }

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string path = Path.Combine(folder, gameObject.name + ".fbx");

                MethodInfo exportMethod = exporterType.GetMethod(
                    "ExportObject",
                    new Type[] { typeof(string), typeof(GameObject), optionsType }
                );

                if (exportMethod == null)
                {
                    Debug.LogWarning("FBX Export method not found.");
                    return;
                }

                exportMethod.Invoke(null, new object[] { path, gameObject, options });

                AssetDatabase.Refresh();
            }
            catch (Exception e)
            {
                Debug.LogError("FBX export failed: " + e.Message);
            }
        }
    }
}