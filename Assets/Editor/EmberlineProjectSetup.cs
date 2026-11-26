using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Emberline.EditorTools
{
    /// <summary>
    /// First-open assistant: creates an editable scene (actual tiles/colliders/characters)
    /// and registers it for standalone builds. Safe on subsequent opens.
    /// </summary>
    [InitializeOnLoad]
    public static class EmberlineProjectSetup
    {
        private const string ScenePath = "Assets/Scenes/Level1.unity";
        private static bool spriteImportsChecked;
        static EmberlineProjectSetup()
        {
            EditorApplication.delayCall += EnsureReady;
        }
        private static void EnsureReady()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += EnsureReady;
                return;
            }
            EnsureSpriteImports();
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
            {
                // All sprites need their automatic import pass before baking the scene.
                if (AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Art/Hero/kip_idle_0.png") == null)
                {
                    Debug.LogWarning("Emberline: sprite import not complete. Use Emberline > 1. Create Level 1 if the scene does not appear.");
                    return;
                }
                CreateLevelScene();
            }
            else EnsureBuildSettings();
        }
        private static void EnsureSpriteImports()
        {
            if (spriteImportsChecked) return;
            spriteImportsChecked=true;
            string[] artFiles=System.IO.Directory.GetFiles("Assets/Resources/Art","*.png",
                System.IO.SearchOption.AllDirectories);
            foreach (string file in artFiles)
            {
                string path=file.Replace('\\','/');
                var importer=AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer!=null &&
                   (importer.textureType!=TextureImporterType.Sprite ||
                    importer.filterMode!=FilterMode.Point || importer.spritePixelsPerUnit!=32f))
                    importer.SaveAndReimport();
            }
        }
        [MenuItem("Emberline/1. Create or Rebuild Level 1")]
        public static void CreateLevelScene()
        {
            if (EditorApplication.isPlaying) { Debug.LogWarning("Exit Play mode before rebuilding."); return; }
            if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var director=new GameObject("GAME DIRECTOR");
            director.AddComponent<GameDirector>();
            var cam=new GameObject("Main Camera");
            cam.tag="MainCamera";
            cam.transform.position=new Vector3(12f,2.15f,-10f);
            var camera=cam.AddComponent<Camera>();
            camera.orthographic=true;
            camera.orthographicSize=5.55f;
            camera.backgroundColor=new Color(.055f,.084f,.15f);
            cam.AddComponent<AudioListener>();
            cam.AddComponent<CameraFollow>();
            var level=new GameObject("LEVEL 1 - Emberline Skyway").AddComponent<LevelBuilder>();
            level.CreateLevel();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene,ScenePath);
            EnsureBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("Emberline Level 1 ready! Open Assets/Scenes/Level1 and press Play. Use Emberline > 2. Build for Windows when done.");
        }
        private static void EnsureBuildSettings()
        {
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath,true) };
        }
        [MenuItem("Emberline/2. Build Windows Standalone")]
        public static void BuildWindows()
        {
            EnsureBuildSettings();
            string output="Builds/Windows/Emberline.exe";
            System.IO.Directory.CreateDirectory("Builds/Windows");
            var options = new BuildPlayerOptions
            {
                scenes=new[] {ScenePath},
                locationPathName=output,
                target=BuildTarget.StandaloneWindows64,
                options=BuildOptions.None
            };
            var report=BuildPipeline.BuildPlayer(options);
            if (report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded)
                Debug.Log("Standalone created in Builds/Windows. ZIP the entire folder, not only the EXE.");
            else Debug.LogError("Windows build did not succeed. Install the Windows Build Support module through Unity Hub.");
        }
    }
}
