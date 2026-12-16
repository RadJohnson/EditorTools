using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace RADJ_Tools
{
    public class FolderStructureSetup : EditorWindow
    {
        private static FolderStructureSetup window;
        Vector2 scrollPos;

        //Code
        private bool includeScripts = true;
        private bool includeShaders = true;
        private bool includeScriptableObjects = true;
        private bool includeInputSystem = true;
        private bool editorScripts = true;

        //Art
        private bool includeModels = true;
        private bool includeMaterials = true;
        private bool includeTextures = true;
        private bool includeAnimation = true;


        //Audio
        private bool includeMusic = true;
        private bool includeSFX = true;


        //UI / Scene management
        private bool includeScenes = true;
        private bool includePrefabs = true;
        private bool includePostProcessing = true;
        private bool includeUiAssets = true;

        //Documentation
        private bool includeDesignDocumentation = true;
        private bool includeConceptArt = true;
        private bool includeTechnicalDocs = true;

        //For use in built projects to allow for new files ot be added to the game when built 
        private bool includeStreamingAssets = true;

        public static void InitialiseWindow()
        {
            window = GetWindow<FolderStructureSetup>("Folder Structure Setup");
            window.Show();
        }

        void OnGUI()
        {
            //GUILayout.BeginVertical();
            EditorGUILayout.LabelField("Folder Structure Setup", EditorStyles.boldLabel);

            scrollPos = GUILayout.BeginScrollView(scrollPos, false, true);


            if (GUILayout.Button("Generate folder Structure", GUILayout.Height(30), GUILayout.ExpandWidth(true)))
            {
                CreateFolders();
            }

            GUILayout.Space(10);

            if (GUILayout.Button("Turn all options off", GUILayout.Height(30), GUILayout.ExpandWidth(true)))
            {
                SetAllOptions(false);
            }

            GUILayout.Space(10);

            if (GUILayout.Button("Turn all options on", GUILayout.Height(30), GUILayout.ExpandWidth(true)))
            {
                SetAllOptions(true);
            }

            GUILayout.Space(10);


            //need to change this I think so that it is easier to understand
            GUILayout.Label("Project Folders", EditorStyles.boldLabel);

            GUILayout.Space(5);


            GUILayout.Label("Code", EditorStyles.boldLabel);

            includeScripts = EditorGUILayout.ToggleLeft("Scripts", includeScripts);
            includeShaders = EditorGUILayout.ToggleLeft("Shaders", includeShaders);
            includeScriptableObjects = EditorGUILayout.ToggleLeft("Scriptable Objects", includeScriptableObjects);
            includeInputSystem = EditorGUILayout.ToggleLeft("Input System", includeInputSystem);
            editorScripts = EditorGUILayout.ToggleLeft("Editor Scripts", editorScripts);

            GUILayout.Space(5);

            GUILayout.Label("Art", EditorStyles.boldLabel);

            includeModels = EditorGUILayout.ToggleLeft("Models", includeModels);
            includeMaterials = EditorGUILayout.ToggleLeft("Materials", includeMaterials);
            includeTextures = EditorGUILayout.ToggleLeft("Textures", includeTextures);
            includeAnimation = EditorGUILayout.ToggleLeft("Animation", includeAnimation);

            GUILayout.Space(5);

            GUILayout.Label("Audio", EditorStyles.boldLabel);

            includeMusic = EditorGUILayout.ToggleLeft("Music", includeMusic);
            includeSFX = EditorGUILayout.ToggleLeft("SFX", includeSFX);

            GUILayout.Space(5);

            GUILayout.Label("Level / UI", EditorStyles.boldLabel);

            includeScenes = EditorGUILayout.ToggleLeft("Scenes", includeScenes);
            includePrefabs = EditorGUILayout.ToggleLeft("Prefabs", includePrefabs);
            includePostProcessing = EditorGUILayout.ToggleLeft("Post Processing", includePostProcessing);
            includeUiAssets = EditorGUILayout.ToggleLeft("UI Assets", includeUiAssets);

            GUILayout.Space(5);

            GUILayout.Label("Documentation", EditorStyles.boldLabel);

            includeDesignDocumentation = EditorGUILayout.ToggleLeft("Design Documentation", includeDesignDocumentation);
            includeConceptArt = EditorGUILayout.ToggleLeft("Concept Art", includeConceptArt);
            includeTechnicalDocs = EditorGUILayout.ToggleLeft("Technical Docs", includeTechnicalDocs);
            
            GUILayout.Space(5);
            
            GUILayout.Label("StreamingAssets", EditorStyles.boldLabel);
            includeStreamingAssets = EditorGUILayout.ToggleLeft("StreamingAssets", includeStreamingAssets);
            
            GUILayout.EndScrollView();

            if (window)
            {
                window.Repaint();
            }
        }

        void SetAllOptions(bool value)
        {
            includeScripts = includeShaders = includeScriptableObjects = includeInputSystem = editorScripts =
                includeModels = includeMaterials = includeTextures = includeAnimation = includeMusic =
                    includeSFX = includeScenes = includePrefabs = includePostProcessing = includeUiAssets =
                        includeDesignDocumentation = includeConceptArt = includeTechnicalDocs = value;
        }

        void CreateFolders()
        {
            Debug.Log("Generating folder Structure");
            string assetPath = Application.dataPath; // the project's Assets directory

            // Parent folders (Code, Art, ...) are created automatically by
            // Directory.CreateDirectory whenever at least one child is selected.
            var directoriesToCreate = new List<string>();

            if (includeScripts) directoriesToCreate.Add("Code/Scripts");
            if (includeShaders) directoriesToCreate.Add("Code/Shaders");
            if (includeScriptableObjects) directoriesToCreate.Add("Code/ScriptableObjects");
            if (includeInputSystem) directoriesToCreate.Add("Code/InputSystem");
            if (editorScripts) directoriesToCreate.Add("Code/Editor");

            if (includeModels) directoriesToCreate.Add("Art/Models");
            if (includeMaterials) directoriesToCreate.Add("Art/Materials");
            if (includeTextures) directoriesToCreate.Add("Art/Textures");
            if (includeAnimation) directoriesToCreate.Add("Art/Animation");

            if (includeMusic) directoriesToCreate.Add("Audio/Music");
            if (includeSFX) directoriesToCreate.Add("Audio/SFX");

            if (includeScenes) directoriesToCreate.Add("LevelDesign/Scenes");
            if (includePrefabs) directoriesToCreate.Add("LevelDesign/Prefabs");
            if (includePostProcessing) directoriesToCreate.Add("LevelDesign/PostProcessing");
            if (includeUiAssets) directoriesToCreate.Add("LevelDesign/UI");

            if (includeDesignDocumentation) directoriesToCreate.Add("Documentation/Design");
            if (includeConceptArt) directoriesToCreate.Add("Documentation/ConceptArt");
            if (includeTechnicalDocs) directoriesToCreate.Add("Documentation/Technical");

            foreach (string dir in directoriesToCreate)
            {
                string fullPath = Path.Combine(assetPath, dir);

                if (!Directory.Exists(fullPath))
                {
                    Directory.CreateDirectory(fullPath);
                    Debug.Log("Created: " + fullPath);
                }
            }

            AssetDatabase.Refresh();
        }
    }
}