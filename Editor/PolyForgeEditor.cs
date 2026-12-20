/*************************************************************************
* 
* @file [PolyForgeEditor.cs]
*
* @description A simple and easy-to-use Unity Editor tool to combine multiple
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
    /// <summary>
    /// Editor window that combines multiple meshes into a single mesh.
    /// The window is split into four sections: Options, Configuration, Modifiers and Source.
    /// </summary>
    public class PolyForgeEditor : EditorWindow
    {
        /// <summary>
        /// Saves, loads and resets the window settings using EditorPrefs.
        /// </summary>
        public class WindowPreferences
        {
            /// <summary>Window that owns the settings handled by this class.</summary>
            private PolyForgeEditor _polyforgeEditor;

            /// <summary>
            /// Creates the preferences handler for the given window.
            /// </summary>
            /// <param name="polyforgeEditor">Window whose settings are stored.</param>
            public WindowPreferences(PolyForgeEditor polyforgeEditor)
            {
                _polyforgeEditor = polyforgeEditor;
            }

            /// <summary>
            /// Writes every window setting to EditorPrefs so it persists between sessions.
            /// </summary>
            public void SavePreferences()
            {
                // Mesh name, material asset path and mesh save folder
                EditorPrefs.SetString("MeshName", _polyforgeEditor._meshName);

                EditorPrefs.SetString(
                    "MeshMaterial",
                    _polyforgeEditor._meshMaterial
                        ? AssetDatabase.GetAssetPath(_polyforgeEditor._meshMaterial)
                        : ""
                );

                EditorPrefs.SetString("MeshPath", _polyforgeEditor.meshPath);


                // Toggle settings
                EditorPrefs.SetBool("DisableOriginals", _polyforgeEditor._disableOriginals);
                EditorPrefs.SetBool("GeneratePrefab", _polyforgeEditor._generatePrefab);
                EditorPrefs.SetBool("GenerateFBX", _polyforgeEditor._generateFBX);
                EditorPrefs.SetBool("EmbedTextures", _polyforgeEditor._embedTextures);
                EditorPrefs.SetBool("FlipNormals", _polyforgeEditor._flipNormals);
                EditorPrefs.SetBool("RecalculateNormals", _polyforgeEditor._recalculateNormals);
                EditorPrefs.SetBool("RecalculateTangents", _polyforgeEditor._recalculateTangents);
                EditorPrefs.SetBool("GenerateLightmapUVs", _polyforgeEditor._generateLightmapUVs);


                // Save folders for the prefab and the FBX file
                EditorPrefs.SetString("PrefabPath", _polyforgeEditor.prefabPath);
                EditorPrefs.SetString("FBXPath", _polyforgeEditor.fbxPath);


                // Dropdown settings are stored as integers
                EditorPrefs.SetInt("FBXFormat", (int)_polyforgeEditor._fbxFormat);
                EditorPrefs.SetInt("VertexLimitBit", (int)_polyforgeEditor._vertexLimitBit);
                EditorPrefs.SetInt("MaterialType", (int)_polyforgeEditor._materialType);
                EditorPrefs.SetInt("ColliderType", (int)_polyforgeEditor._colliderType);
                EditorPrefs.SetInt("PivotPosition", (int)_polyforgeEditor._pivotPosition);
            }

            /// <summary>
            /// Reads the saved window settings from EditorPrefs.
            /// A setting without a saved value keeps its current (default) value.
            /// </summary>
            public void LoadPreferences()
            {
                // Mesh name
                _polyforgeEditor._meshName =
                    EditorPrefs.HasKey("MeshName")
                        ? EditorPrefs.GetString("MeshName")
                        : _polyforgeEditor._meshName;


                // Material, loaded from the saved asset path
                _polyforgeEditor._meshMaterial =
                    EditorPrefs.HasKey("MeshMaterial") &&
                    !string.IsNullOrEmpty(EditorPrefs.GetString("MeshMaterial"))
                        ? AssetDatabase.LoadAssetAtPath<Material>(
                            EditorPrefs.GetString("MeshMaterial")
                        )
                        : _polyforgeEditor._meshMaterial;


                // Mesh save folder
                _polyforgeEditor.meshPath =
                    EditorPrefs.HasKey("MeshPath")
                        ? EditorPrefs.GetString("MeshPath")
                        : _polyforgeEditor.meshPath;


                // Toggle settings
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

                // Embed Textures is enabled by default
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


                // Prefab and FBX save folders
                _polyforgeEditor.prefabPath =
                    EditorPrefs.HasKey("PrefabPath")
                        ? EditorPrefs.GetString("PrefabPath")
                        : _polyforgeEditor.prefabPath;

                _polyforgeEditor.fbxPath =
                    EditorPrefs.HasKey("FBXPath")
                        ? EditorPrefs.GetString("FBXPath")
                        : _polyforgeEditor.fbxPath;


                // Dropdown settings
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

            /// <summary>
            /// Resets every window setting and the source list to its default value,
            /// then saves the defaults.
            /// </summary>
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
                _polyforgeEditor._embedTextures = true;
                _polyforgeEditor._isCombining = false;
                _polyforgeEditor._flipNormals = false;
                _polyforgeEditor._recalculateNormals = false;
                _polyforgeEditor._recalculateTangents = false;
                _polyforgeEditor._generateLightmapUVs = false;

                _polyforgeEditor._fbxFormat = FbxFormat.Binary;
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

        /// <summary>
        /// Draws every control of the window: fields, dropdowns, the source area and the buttons.
        /// </summary>
        public class WindowInterface
        {
            /// <summary>Window that owns the settings edited by this class.</summary>
            private PolyForgeEditor _polyforgeEditor;

            /// <summary>
            /// Creates the interface drawer for the given window.
            /// </summary>
            /// <param name="polyforgeEditor">Window that the controls belong to.</param>
            public WindowInterface(PolyForgeEditor polyforgeEditor)
            {
                _polyforgeEditor = polyforgeEditor;
            }

            /// <summary>
            /// Draws the Disable Originals toggle and saves the setting when it changes.
            /// </summary>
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

            /// <summary>
            /// Draws the Generate Prefab toggle and saves the setting when it changes.
            /// </summary>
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

            /// <summary>
            /// Draws the Generate FBX toggle with its Embed Textures and FBX Format options.
            /// The controls are disabled when the FBX Exporter package is not installed.
            /// </summary>
            public void DrawGenerateFBXField()
            {
                bool hasFBX = _polyforgeEditor.helpers.HasFBXExporter();

                EditorGUI.BeginDisabledGroup(!hasFBX);

                bool generate = EditorGUILayout.Toggle(
                    new GUIContent("Generate FBX", hasFBX ? "Generate an FBX for the combined mesh" : "FBX Exporter package is not installed"),
                    _polyforgeEditor._generateFBX
                );

                // FBX sub-options are only shown while FBX generation is enabled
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

                // Force the option off when the exporter is missing, otherwise save the change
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
                    EditorGUILayout.HelpBox("FBX Exporter package is not installed. Install it from the Package Manager to enable FBX export.", MessageType.Info);
                }
            }

            /// <summary>
            /// Draws the Flip Normals toggle and saves the setting when it changes.
            /// </summary>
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

            /// <summary>
            /// Draws the Recalculate Normals toggle and saves the setting when it changes.
            /// </summary>
            public void DrawRecalculateNormalsField()
            {
                bool recalcNormals = EditorGUILayout.Toggle(
                    new GUIContent("Recalculate Normals", "Recalculate normals for the combined mesh"),
                    _polyforgeEditor._recalculateNormals
                );

                if (recalcNormals != _polyforgeEditor._recalculateNormals)
                {
                    _polyforgeEditor._recalculateNormals = recalcNormals;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }

            /// <summary>
            /// Draws the Recalculate Tangents toggle and saves the setting when it changes.
            /// </summary>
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

            /// <summary>
            /// Draws the Generate Lightmap UVs toggle and saves the setting when it changes.
            /// </summary>
            public void DrawGenerateLightmapUVsField()
            {
                bool generateLightmapUVs = EditorGUILayout.Toggle(
                    new GUIContent("Generate Lightmap UVs", "Generate secondary UVs for lightmapping"),
                    _polyforgeEditor._generateLightmapUVs
                );

                if (generateLightmapUVs != _polyforgeEditor._generateLightmapUVs)
                {
                    _polyforgeEditor._generateLightmapUVs = generateLightmapUVs;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }


            /// <summary>
            /// Draws the mesh name field. An empty name falls back to "Combined Mesh".
            /// </summary>
            public void DrawNameField()
            {
                string meshName = EditorGUILayout.TextField(
                    new GUIContent("Name", "Name of the mesh"),
                    _polyforgeEditor._meshName
                );

                // Never allow an empty name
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

            /// <summary>
            /// Draws the material field. It is only visible when the material type is Single.
            /// </summary>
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

            /// <summary>
            /// Draws the pivot object field. It is only visible when the pivot position is GameObject.
            /// </summary>
            public void DrawPivotPositionObjectField()
            {
                if (_polyforgeEditor._pivotPosition == PivotPosition.GameObject)
                {
                    EditorGUI.indentLevel++;

                    _polyforgeEditor._pivotObject = (Transform)EditorGUILayout.ObjectField(
                        new GUIContent("Pivot Object", "Select the GameObject to use as the pivot"),
                        _polyforgeEditor._pivotObject,
                        typeof(Transform),
                        true
                    );

                    EditorGUI.indentLevel--;
                }
            }


            /// <summary>
            /// Draws the prefab save folder field with a Browse button.
            /// It is only visible when Generate Prefab is enabled. Paths outside the Assets folder are rejected.
            /// </summary>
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
                    // A prefab must be saved inside the Assets folder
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
                        // Convert the absolute path to a project-relative path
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

            /// <summary>
            /// Draws the FBX save folder field with a Browse button.
            /// It is only visible when Generate FBX is enabled.
            /// </summary>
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
                        // Convert the absolute path to a project-relative path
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

            /// <summary>
            /// Draws the mesh asset save folder field with a Browse button.
            /// Paths outside the Assets folder are rejected.
            /// </summary>
            public void DrawMeshPathField()
            {
                GUILayout.BeginHorizontal();

                string path = EditorGUILayout.TextField(
                    new GUIContent("Mesh Location", "Path to save the combined mesh"),
                    _polyforgeEditor.meshPath
                );

                if (path != _polyforgeEditor.meshPath)
                {
                    // A mesh asset must be saved inside the Assets folder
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
                        // Convert the absolute path to a project-relative path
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

            /// <summary>
            /// Draws the Vertex Limit dropdown (16-bit or 32-bit index format).
            /// </summary>
            public void DrawVertexLimitDropdown()
            {
                VertexLimitBit selected = (VertexLimitBit)EditorGUILayout.EnumPopup(
                    new GUIContent(
                        "Vertex Limit",
                        "16-bit: supports up to 65,535 vertices.\n32-bit: supports more than 65,535 vertices."
                    ),
                    _polyforgeEditor._vertexLimitBit
                );

                if (selected != _polyforgeEditor._vertexLimitBit)
                {
                    _polyforgeEditor._vertexLimitBit = selected;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }

            /// <summary>
            /// Draws the Material Type dropdown (Single or Separate).
            /// </summary>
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

            /// <summary>
            /// Draws the Collider Type dropdown (None, Mesh Collider or Copy Collider).
            /// </summary>
            public void DrawColliderTypeDropdown()
            {
                ColliderType selected = (ColliderType)EditorGUILayout.EnumPopup(
                    new GUIContent(
                        "Collider Type",
                        "None: No colliders are added.\nMesh Collider: Generates a mesh collider.\nCopy Collider: Duplicates the source colliders."
                    ),
                    _polyforgeEditor._colliderType
                );

                if (selected != _polyforgeEditor._colliderType)
                {
                    _polyforgeEditor._colliderType = selected;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }

            /// <summary>
            /// Draws the Pivot Position dropdown (Default, World Origin, GameObject or Source Object).
            /// </summary>
            public void DrawPivotPositionDropdown()
            {
                PivotPosition selected = (PivotPosition)EditorGUILayout.EnumPopup(
                    new GUIContent(
                        "Pivot Position",
                        "Default: Sets the pivot to the center of the combined mesh.\n" +
                        "World Origin: Places the pivot at the world origin (0, 0, 0).\n" +
                        "GameObject: Uses the position of the selected GameObject as the pivot.\n" +
                        "Source Object: Uses the position of the selected source object as the pivot."
                    ),
                    _polyforgeEditor._pivotPosition
                );

                if (selected != _polyforgeEditor._pivotPosition)
                {
                    _polyforgeEditor._pivotPosition = selected;
                    _polyforgeEditor.windowPreferences.SavePreferences();
                }
            }


            /// <summary>
            /// Draws the Source area: a scrollable grid of the dropped meshes, each with its
            /// preview, name and Remove / Pivot / Flip Normals buttons, plus the Clear All button.
            /// </summary>
            public void DrawMeshPreviewAreaField()
            {
                // Remove deleted objects from the source list
                _polyforgeEditor.helpers.RemoveDestroyedMeshes();

                if (_meshes == null)
                {
                    _meshes = new GameObject[0];
                }

                // Select the first source object automatically when the pivot mode needs one
                if (_polyforgeEditor._pivotPosition == PivotPosition.SourceObject
                && _polyforgeEditor._selectedSourceIndex == -1 && _meshes.Length > 0)
                {
                    _polyforgeEditor._selectedSourceIndex = 0;
                }

                // Layout settings of the grid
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

                // Show a hint when no meshes have been added yet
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

                // Calculate the size of each preview box and of the scrollable content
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

                    // Position of this mesh inside the grid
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

                    // The remove button can change the list, so the loop index and count are passed by reference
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

                    // The flip button sits next to the pivot button when the pivot button is visible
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

            /// <summary>
            /// Draws the preview image of a source object inside the given rectangle.
            /// </summary>
            /// <param name="rect">Area where the preview is drawn.</param>
            /// <param name="gameObject">Source object to preview.</param>
            public void DrawMeshPreview(Rect rect, GameObject gameObject)
            {
                GUI.Box(rect, GUIContent.none);

                if (!gameObject)
                {
                    return;
                }

                Texture preview = null;

                MeshFilter meshFilter = gameObject.GetComponent<MeshFilter>();

                // Prefer the mesh preview and fall back to the object thumbnail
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


            /// <summary>
            /// Draws the Remove button of a source mesh and removes the mesh from the list when it is clicked.
            /// The button is disabled while a combine operation is running.
            /// </summary>
            /// <param name="boxRect">Preview box of the mesh.</param>
            /// <param name="i">Index of the mesh in the list, adjusted after a removal.</param>
            /// <param name="count">Number of meshes in the list, adjusted after a removal.</param>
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

                    // Also remove the mesh from the flip normals list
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

            /// <summary>
            /// Draws the Pivot button of a source mesh. Clicking it makes that mesh the pivot source.
            /// </summary>
            /// <param name="boxRect">Preview box of the mesh.</param>
            /// <param name="i">Index of the mesh in the list.</param>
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
                GUI.color = isSelected ? new Color(0.4f, 0.8f, 1f) : _inactiveButtonColor;

                if (GUI.Button(rect, "●"))
                {
                    _polyforgeEditor._selectedSourceIndex = i;
                }

                GUI.color = previousColor;
                GUI.enabled = true;
            }

            /// <summary>
            /// Draws the Flip Normals button of a source mesh. Clicking it adds or removes the mesh
            /// from the list of meshes whose normals are flipped. Only visible when Flip Normals is enabled.
            /// </summary>
            /// <param name="rect">Area of the button.</param>
            /// <param name="i">Index of the mesh in the list.</param>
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
                GUI.color = isSelected ? Color.green : _inactiveButtonColor;

                if (GUI.Button(rect, "~"))
                {
                    // Toggle the selection state of this mesh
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


            /// <summary>
            /// Draws the Clear All button at the bottom of the source area and clears the source list when clicked.
            /// The button is disabled when the list is empty or while a combine operation is running.
            /// </summary>
            /// <param name="outerRect">Outer rectangle of the source area.</param>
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

            /// <summary>
            /// Draws the Forge and Reset buttons at the bottom of the window.
            /// </summary>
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

                // Forge button: starts the combine operation
                EditorGUI.BeginDisabledGroup(!canCombine);
                if (GUILayout.Button("Forge", buttonStyle, GUILayout.Height(42)))
                {
                    _polyforgeEditor._isCombining = true;

                    _polyforgeEditor.CombineMesh();
                }

                EditorGUI.EndDisabledGroup();

                GUILayout.Space(spacing);

                // Reset button: restores all settings to their defaults
                if (GUILayout.Button("Reset", buttonStyle, GUILayout.Height(42), GUILayout.Width(150)))
                {
                    _polyforgeEditor.windowPreferences.ResetFields();
                }

                GUILayout.EndHorizontal();

                GUILayout.EndVertical();

                // Keep the window updating while a combine operation is running
                if (_polyforgeEditor._isCombining)
                {
                    _polyforgeEditor.Repaint();
                }
            }

        }

        /// <summary>
        /// Helper methods for asset paths, names, pivots, colliders and FBX detection.
        /// </summary>
        public class Helpers
        {
            /// <summary>Window that owns the settings used by this class.</summary>
            private PolyForgeEditor _polyforgeEditor;

            /// <summary>
            /// Creates the helper for the given window.
            /// </summary>
            /// <param name="polyforgeEditor">Window that the helper belongs to.</param>
            public Helpers(PolyForgeEditor polyforgeEditor)
            {
                _polyforgeEditor = polyforgeEditor;
            }



            /// <summary>
            /// Adds a GameObject and all of its children that have a MeshFilter to the list.
            /// Objects that are already in the list are skipped.
            /// </summary>
            /// <param name="gameObject">Object to search, including its children.</param>
            /// <param name="list">List that receives the objects with a MeshFilter.</param>
            public void AddMeshObjects(GameObject gameObject, List<GameObject> list)
            {
                if (gameObject.GetComponent<MeshFilter>() && !list.Contains(gameObject))
                {
                    list.Add(gameObject);
                }

                // Search all children recursively
                foreach (Transform child in gameObject.transform)
                {
                    AddMeshObjects(child.gameObject, list);
                }
            }

            /// <summary>
            /// Disables all source objects when the Disable Originals option is enabled.
            /// </summary>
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

            /// <summary>
            /// Removes source objects that were deleted from the scene from the source list
            /// and from the flip normals list. The selected pivot source is kept pointing at the
            /// same object, or cleared if that object was deleted.
            /// </summary>
            public void RemoveDestroyedMeshes()
            {
                if (_meshes != null)
                {
                    // Remember the selected pivot source so its index can be restored after the cleanup
                    GameObject selectedObject = null;
                    int selectedIndex = _polyforgeEditor._selectedSourceIndex;

                    if (selectedIndex >= 0 && selectedIndex < _meshes.Length)
                    {
                        selectedObject = _meshes[selectedIndex];
                    }

                    List<GameObject> validMeshes = new List<GameObject>();

                    for (int i = 0; i < _meshes.Length; i++)
                    {
                        if (_meshes[i])
                        {
                            validMeshes.Add(_meshes[i]);
                        }
                    }

                    if (validMeshes.Count != _meshes.Length)
                    {
                        _meshes = validMeshes.ToArray();
                        _polyforgeEditor._selectedSourceIndex = selectedObject ? validMeshes.IndexOf(selectedObject) : -1;
                    }
                }

                _polyforgeEditor._flipNormalsObjects.RemoveAll(item => !item);
            }

            /// <summary>
            /// Returns a name that does not clash with an existing mesh, prefab or FBX asset.
            /// A numeric suffix such as " - 01" is added when the name is already used.
            /// </summary>
            /// <param name="name">Wanted base name.</param>
            /// <param name="meshPath">Folder of the mesh assets.</param>
            /// <param name="prefabPath">Folder of the prefab assets.</param>
            /// <param name="fbxPath">Folder of the FBX assets.</param>
            /// <returns>A unique name.</returns>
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

            /// <summary>
            /// Creates a new GameObject with a MeshFilter and a MeshRenderer.
            /// </summary>
            /// <param name="name">Name of the new object.</param>
            /// <returns>The created GameObject.</returns>
            public GameObject CreateGameObject(string name)
            {
                GameObject gameObject = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));

                return gameObject;
            }


            /// <summary>
            /// Checks whether a mesh, prefab or FBX file with the given name already exists.
            /// </summary>
            private bool AssetExists(string name, string meshPath, string prefabPath, string fbxPath)
            {
                string meshAssetPath = Path.Combine(meshPath, name + ".asset");
                string prefabAssetPath = Path.Combine(prefabPath, name + ".prefab");
                string fbxAssetPath = Path.Combine(fbxPath, name + ".fbx");

                return File.Exists(meshAssetPath) || File.Exists(prefabAssetPath) || File.Exists(fbxAssetPath);
            }

            /// <summary>
            /// Returns a file path that does not clash with an existing file.
            /// A numeric suffix such as " - 01" is added when the file already exists.
            /// </summary>
            /// <param name="baseName">File name without the extension.</param>
            /// <param name="folderPath">Folder that contains the file.</param>
            /// <param name="extension">File extension, including the dot.</param>
            /// <returns>A unique asset path that uses forward slashes.</returns>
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


            /// <summary>
            /// Assigns the selected material to the renderer, if a material is set.
            /// </summary>
            /// <param name="meshRenderer">Renderer that receives the material.</param>
            public void SetMaterial(MeshRenderer meshRenderer)
            {
                if (_polyforgeEditor._meshMaterial)
                {
                    meshRenderer.material = _polyforgeEditor._meshMaterial;
                }
            }

            /// <summary>
            /// Adds a collider of the same type to the target and copies all settings from the original.
            /// </summary>
            /// <param name="original">Collider to copy.</param>
            /// <param name="target">Object that receives the copy.</param>
            public void CopyCollider(Collider original, GameObject target)
            {
                Collider collider = (Collider)target.AddComponent(original.GetType());

                EditorUtility.CopySerialized(original, collider);
            }


            /// <summary>
            /// Calculates the default pivot: the center of the mesh surface, weighted by triangle area.
            /// </summary>
            /// <param name="vertices">Vertices of the mesh.</param>
            /// <param name="triangles">Triangle indices of the mesh.</param>
            /// <returns>The pivot in local space.</returns>
            public Vector3 CalculateDefaultPivot(Vector3[] vertices, int[] triangles)
            {
                float totalArea = 0f;
                Vector3 center = Vector3.zero;

                for (int i = 0; i < triangles.Length; i += 3)
                {
                    Vector3 triangleFirstVertex = vertices[triangles[i]];
                    Vector3 triangleSecondVertex = vertices[triangles[i + 1]];
                    Vector3 triangleThirdVertex = vertices[triangles[i + 2]];

                    // Area from the cross product, center as the average of the three vertices
                    float triangleArea = Vector3.Cross(triangleSecondVertex - triangleFirstVertex, triangleThirdVertex - triangleFirstVertex).magnitude * 0.5f;
                    Vector3 triangleCenter = (triangleFirstVertex + triangleSecondVertex + triangleThirdVertex) / 3f;

                    center += triangleCenter * triangleArea;
                    totalArea += triangleArea;
                }

                return center / totalArea;
            }

            /// <summary>
            /// Calculates the world origin (0, 0, 0) in the local space of the given transform.
            /// </summary>
            /// <param name="transform">Transform whose local space is used.</param>
            /// <returns>The pivot in local space.</returns>
            public Vector3 CalculateWorldOriginPivot(Transform transform)
            {
                return transform.InverseTransformPoint(Vector3.zero);
            }

            /// <summary>
            /// Calculates the position of the pivot GameObject in the local space of the given transform.
            /// </summary>
            /// <param name="transform">Transform whose local space is used.</param>
            /// <param name="pivot">GameObject used as the pivot.</param>
            /// <returns>The pivot in local space.</returns>
            public Vector3 CalculateGameObjectPivot(Transform transform, Transform pivot)
            {
                return transform.InverseTransformPoint(pivot.position);
            }

            /// <summary>
            /// Calculates the position of the selected source object in the local space of the given transform.
            /// </summary>
            /// <param name="transform">Transform whose local space is used.</param>
            /// <returns>The pivot in local space, or positive infinity when no valid source object is selected.</returns>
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


            /// <summary>
            /// Makes sure the given folder path is valid and exists, creating missing folders if needed.
            /// Paths outside the Assets folder are replaced by the default path.
            /// </summary>
            /// <param name="path">Folder path to validate.</param>
            /// <param name="defaultPath">Path used when the given path is invalid.</param>
            /// <returns>A valid folder path that ends with a forward slash.</returns>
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

                // Create every missing folder in the path, one level at a time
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

            /// <summary>
            /// Checks whether the FBX Exporter package is installed.
            /// Reflection is used so the tool compiles without the package.
            /// </summary>
            /// <returns>True when the FBX exporter type can be found.</returns>
            public bool HasFBXExporter()
            {
                return Type.GetType("UnityEditor.Formats.Fbx.Exporter.ModelExporter, Unity.Formats.Fbx.Editor") != null;
            }

        }

        /// <summary>Export format of the generated FBX file.</summary>
        private enum FbxFormat
        {
            ASCII,
            Binary
        }

        /// <summary>Index format of the combined mesh, which sets the vertex limit.</summary>
        private enum VertexLimitBit
        {
            _16Bit,
            _32Bit
        }

        /// <summary>Defines how materials are assigned to the combined mesh.</summary>
        private enum MaterialType
        {
            Single,
            Separate
        }

        /// <summary>Defines how colliders are handled for the combined mesh.</summary>
        private enum ColliderType
        {
            None,
            MeshCollider,
            CopyCollider
        }

        /// <summary>Defines where the pivot of the combined mesh is placed.</summary>
        private enum PivotPosition
        {
            Default,
            WorldOrigin,
            GameObject,
            SourceObject
        }

        /// <summary>Color of the Pivot and Flip Normals buttons when they are not selected (light gray).</summary>
        private static readonly Color _inactiveButtonColor = new Color(0.75f, 0.75f, 0.75f, 1f);

        /// <summary>Saves, loads and resets the window settings.</summary>
        public WindowPreferences windowPreferences;

        /// <summary>Draws the controls of the window.</summary>
        public WindowInterface windowInterface;

        /// <summary>Helper methods used by the window.</summary>
        public Helpers helpers;

        // Toggle settings of the Options and Modifiers sections
        private bool _disableOriginals, _generatePrefab, _generateFBX, _embedTextures, _flipNormals, _recalculateNormals, _recalculateTangents, _generateLightmapUVs;

        /// <summary>Save folders for the prefab, the FBX file and the mesh asset.</summary>
        public string prefabPath, fbxPath, meshPath;

        // Dropdown settings
        private FbxFormat _fbxFormat = FbxFormat.Binary;
        private VertexLimitBit _vertexLimitBit;
        private MaterialType _materialType;
        private ColliderType _colliderType;
        private PivotPosition _pivotPosition;

        /// <summary>Name of the combined mesh.</summary>
        private string _meshName;

        /// <summary>Material used when the material type is Single.</summary>
        private Material _meshMaterial;

        /// <summary>Object used as the pivot when the pivot position is GameObject.</summary>
        private Transform _pivotObject;

        /// <summary>Source objects that are combined. Static so the list is kept when the window is reloaded.</summary>
        private static GameObject[] _meshes;

        /// <summary>Source objects whose normals are flipped.</summary>
        private List<GameObject> _flipNormalsObjects = new List<GameObject>();

        /// <summary>True while a combine operation is running.</summary>
        private bool _isCombining;

        /// <summary>Index of the source object used as the pivot, or -1 when none is selected.</summary>
        private int _selectedSourceIndex = -1;

        /// <summary>Scroll position of the source area.</summary>
        private Vector2 _meshScroll;

        /// <summary>Scroll position of the whole window.</summary>
        private Vector2 _windowScroll;


        /// <summary>
        /// Opens the PolyForge window from the Tools menu. The window has a fixed size.
        /// </summary>
        [MenuItem("Tools/OrbitWorks STUDIOS/PolyForge")]
        public static void Open()
        {
            PolyForgeEditor window = GetWindow<PolyForgeEditor>("PolyForge");
            window.minSize = new Vector2(600, 900);
            window.maxSize = new Vector2(600, 900);
        }

        /// <summary>
        /// Creates the helper objects and loads the saved settings when the window is enabled.
        /// </summary>
        private void OnEnable()
        {
            windowPreferences = new WindowPreferences(this);
            windowInterface = new WindowInterface(this);
            helpers = new Helpers(this);

            windowPreferences.LoadPreferences();

            EditorApplication.hierarchyChanged += OnHierarchyChanged;
        }

        /// <summary>
        /// Stops listening for hierarchy changes when the window is disabled.
        /// </summary>
        private void OnDisable()
        {
            EditorApplication.hierarchyChanged -= OnHierarchyChanged;
        }

        /// <summary>
        /// Repaints the window when the scene hierarchy changes.
        /// </summary>
        private void OnHierarchyChanged()
        {
            Repaint();
        }

        /// <summary>
        /// Draws the window: the Options, Configuration, Modifiers and Source sections and the buttons.
        /// </summary>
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

            _windowScroll = GUILayout.BeginScrollView(_windowScroll);

            GUILayout.BeginHorizontal();
            GUILayout.Space(padding);
            GUILayout.BeginVertical();

            // Options section
            GUILayout.Label("OPTIONS", headerStyle, GUILayout.ExpandWidth(true));
            GUILayout.Space(10);

            windowInterface.DrawDisableOriginalsField();

            GUILayout.Space(5);

            windowInterface.DrawGeneratePrefabField();
            windowInterface.DrawPrefabPathField();

            windowInterface.DrawGenerateFBXField();
            windowInterface.DrawFBXPathField();

            GUILayout.Space(5);

            windowInterface.DrawVertexLimitDropdown();

            // Configuration section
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

            // Modifiers section
            GUILayout.Space(14);
            GUILayout.Label("MODIFIERS", headerStyle, GUILayout.ExpandWidth(true));
            GUILayout.Space(10);

            windowInterface.DrawFlipNormalsField();
            windowInterface.DrawRecalculateNormalsField();
            windowInterface.DrawRecalculateTangentsField();
            windowInterface.DrawGenerateLightmapUVsField();

            // Source section
            GUILayout.Space(14);
            GUILayout.Label("SOURCE", headerStyle, GUILayout.ExpandWidth(true));
            GUILayout.Space(10);

            windowInterface.DrawMeshPreviewAreaField();

            GUILayout.Space(10);

            // The buttons are disabled in play mode
            EditorGUI.BeginDisabledGroup(EditorApplication.isPlaying);
            windowInterface.DrawControlButtons();
            EditorGUI.EndDisabledGroup();

            GUILayout.EndVertical();
            GUILayout.Space(padding);
            GUILayout.EndHorizontal();

            GUILayout.EndScrollView();
        }

        /// <summary>
        /// Handles dragging GameObjects into the source area. Dropped objects and their children
        /// that have a MeshFilter are added to the source list.
        /// </summary>
        /// <param name="dropArea">Area that accepts dropped objects.</param>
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

                    // Keep the objects that were added earlier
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

        /// <summary>
        /// Runs the full combine operation: validates the settings, creates the combined object,
        /// applies the pivot, saves the mesh asset, adds colliders and creates the optional prefab and FBX.
        /// </summary>
        public void CombineMesh()
        {
            GameObject combinedGameObject = null;

            try
            {
                // Remove deleted objects from the source list
                helpers.RemoveDestroyedMeshes();

                // Validate the settings before doing any work
                if (_pivotPosition == PivotPosition.GameObject && _pivotObject == null)
                {
                    Debug.LogError("PolyForge: Please assign a pivot object before combining.");
                    return;
                }

                if (_materialType == MaterialType.Single && !_meshMaterial)
                {
                    Debug.LogError("PolyForge: Please assign a material in the window before combining.");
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
                Debug.LogError("PolyForge encountered a critical error: " + e);

                // Destroy the partly created object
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

        /// <summary>
        /// Combines all source meshes into one mesh and assigns it to the given MeshFilter.
        /// With the Single material type all meshes are merged into one submesh.
        /// With the Separate material type meshes that share a material are merged into one submesh per material.
        /// </summary>
        /// <param name="meshFilter">MeshFilter that receives the combined mesh.</param>
        /// <returns>The combined mesh.</returns>
        private Mesh GenerateCombinedMesh(MeshFilter meshFilter)
        {
            Mesh combinedMesh = new Mesh
            {
                name = _meshName,
                indexFormat = _vertexLimitBit == VertexLimitBit._16Bit ? IndexFormat.UInt16 : IndexFormat.UInt32
            };

            if (_materialType == MaterialType.Single)
            {
                // Single material: merge every source mesh into one submesh
                List<CombineInstance> combineInstances = new List<CombineInstance>();

                for (int meshIndex = 0; meshIndex < _meshes.Length; meshIndex++)
                {
                    if (!_meshes[meshIndex])
                    {
                        continue;
                    }

                    MeshFilter meshFilterItem = _meshes[meshIndex].GetComponent<MeshFilter>();

                    if (!meshFilterItem || !meshFilterItem.sharedMesh)
                    {
                        continue;
                    }

                    Mesh currentMesh = meshFilterItem.sharedMesh;

                    // Use a flipped copy for the meshes selected for flipping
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

                combinedMesh.CombineMeshes(combineInstances.ToArray(), true, true);
            }
            else
            {
                // Separate materials: group the submeshes by material
                Dictionary<Material, List<CombineInstance>> materialGroupsDictionary = new Dictionary<Material, List<CombineInstance>>();

                for (int meshIndex = 0; meshIndex < _meshes.Length; meshIndex++)
                {
                    if (!_meshes[meshIndex])
                    {
                        continue;
                    }

                    MeshFilter meshFilterItem = _meshes[meshIndex].GetComponent<MeshFilter>();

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
                        // Skip submeshes without a matching material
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

                List<CombineInstance> finalCombineInstances = new List<CombineInstance>();
                List<Material> materials = new List<Material>();

                // Merge each material group into one mesh, then combine the groups as separate submeshes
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

            // Apply the optional modifiers
            RecalculateNormals(combinedMesh);
            RecalculateTangents(combinedMesh);
            GenerateLightmapUVs(combinedMesh);

            combinedMesh.RecalculateBounds();

            helpers.DisableGameObjects();

            return combinedMesh;
        }

        /// <summary>
        /// Moves the pivot of the combined object according to the selected pivot position.
        /// The vertices are shifted by the pivot offset and the object is moved so it stays in place.
        /// </summary>
        /// <param name="target">Combined object.</param>
        /// <param name="pivot">Pivot object, only used when the pivot position is GameObject.</param>
        private void ChangeMeshPivot(GameObject target, Transform pivot)
        {
            MeshFilter meshFilter = target.GetComponent<MeshFilter>();

            if (!meshFilter || !meshFilter.sharedMesh)
            {
                return;
            }

            // Work on a copy of the mesh
            Mesh mesh = Instantiate(meshFilter.sharedMesh);
            mesh.name = meshFilter.sharedMesh.name;
            Vector3[] vertices = mesh.vertices;

            Transform transform = target.transform;
            Vector3 localPivot = Vector3.zero;

            // Find the new pivot in local space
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

                    // CalculateSourceObjectPivot returns infinity when no valid source object is selected
                    if (float.IsInfinity(localPivot.x))
                    {
                        return;
                    }

                    break;

                default:
                    return;
            }

            // Shift every vertex so the new pivot becomes the origin of the mesh
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] -= localPivot;
            }

            mesh.vertices = vertices;

            mesh.RecalculateBounds();

            meshFilter.sharedMesh = mesh;

            // Move the object by the same offset so the mesh keeps its position in the scene
            transform.position += transform.TransformVector(localPivot);
        }

        /// <summary>
        /// Adds colliders to the combined object according to the selected collider type.
        /// Mesh Collider adds one mesh collider. Copy Collider duplicates the colliders of the source objects as children.
        /// </summary>
        /// <param name="combinedMesh">Combined object that receives the colliders.</param>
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
                // Copy Collider: remove any mesh collider first, then copy the source colliders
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
                        // Each copied collider gets its own child object that keeps the original position, rotation and scale
                        GameObject colliderGameObject = new GameObject($"{mesh.name} - Collider");

                        colliderGameObject.transform.SetParent(combinedMesh.transform, true);
                        colliderGameObject.transform.position = collider.transform.position;
                        colliderGameObject.transform.rotation = collider.transform.rotation;
                        colliderGameObject.transform.localScale = collider.transform.lossyScale;

                        helpers.CopyCollider(collider, colliderGameObject);
                    }
                }
            }
        }

        /// <summary>
        /// Returns a copy of the mesh with inverted normals and reversed triangle winding,
        /// so the mesh faces the opposite direction.
        /// </summary>
        /// <param name="mesh">Mesh to flip. The original mesh is not changed.</param>
        /// <returns>The flipped copy.</returns>
        private Mesh FlipNormals(Mesh mesh)
        {
            Mesh flippedMesh = Instantiate(mesh);

            // Invert every normal
            Vector3[] normals = flippedMesh.normals;

            for (int i = 0; i < normals.Length; i++)
            {
                normals[i] = -normals[i];
            }

            flippedMesh.normals = normals;

            // Swap two vertices of every triangle to reverse the winding order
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

        /// <summary>
        /// Recalculates the normals of the mesh when the Recalculate Normals option is enabled.
        /// </summary>
        /// <param name="mesh">Mesh to update.</param>
        private void RecalculateNormals(Mesh mesh)
        {
            if (!mesh || !_recalculateNormals)
            {
                return;
            }

            mesh.RecalculateNormals();
        }

        /// <summary>
        /// Recalculates the tangents of the mesh when the Recalculate Tangents option is enabled.
        /// </summary>
        /// <param name="mesh">Mesh to update.</param>
        private void RecalculateTangents(Mesh mesh)
        {
            if (!mesh || !_recalculateTangents)
            {
                return;
            }

            mesh.RecalculateTangents();
        }

        /// <summary>
        /// Generates the secondary UV set used for lightmapping when the Generate Lightmap UVs option is enabled.
        /// Nothing is generated when the mesh has no primary UVs.
        /// </summary>
        /// <param name="mesh">Mesh to update.</param>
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

        /// <summary>
        /// Saves the combined mesh as an asset in the mesh folder, creating the folder if needed.
        /// </summary>
        /// <param name="mesh">Mesh to save.</param>
        private void CreateMeshAsset(Mesh mesh)
        {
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

        /// <summary>
        /// Saves the combined object as a prefab when the Generate Prefab option is enabled.
        /// The mesh and materials are assigned to the prefab so it references the saved assets.
        /// </summary>
        /// <param name="gameObject">Combined object to save as a prefab.</param>
        /// <param name="generate">Whether a prefab should be created.</param>
        private void CreatePrefab(GameObject gameObject, bool generate)
        {
            if (!generate)
            {
                return;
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

        /// <summary>
        /// Exports the combined object as an FBX file when the Generate FBX option is enabled.
        /// The FBX Exporter package is accessed through reflection, so this tool does not need the package to compile.
        /// </summary>
        /// <param name="gameObject">Combined object to export.</param>
        /// <param name="generate">Whether an FBX file should be created.</param>
        private void CreateFBX(GameObject gameObject, bool generate)
        {
            if (!generate)
            {
                return;
            }

            if (!helpers.HasFBXExporter())
            {
                Debug.LogWarning("FBX export skipped: the FBX Exporter package is not installed.");
                return;
            }

            try
            {
                // Find the exporter types of the FBX Exporter package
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
                    Debug.LogWarning("PolyForge: FBX Exporter types not found.");
                    return;
                }

                // Create the export options and apply the texture and format settings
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

                // Convert the project-relative folder to an absolute path and create it if needed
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
                    Debug.LogWarning("PolyForge: FBX export method not found.");
                    return;
                }

                exportMethod.Invoke(null, new object[] { path, gameObject, options });

                AssetDatabase.Refresh();
            }
            catch (Exception e)
            {
                Debug.LogError("PolyForge: FBX export failed: " + e.Message);
            }
        }
    }
}