using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Emberline.EditorTools
{
    public static class EmberlineValidator
    {
        [MenuItem("Emberline/3. Validate Level 1 Scene")]
        public static void Validate()
        {
            string path="Assets/Scenes/Level1.unity";
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null)
            {
                Debug.LogError("Emberline: scene missing. Select Emberline > 1. Create or Rebuild Level 1.");
                return;
            }
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != path)
                EditorSceneManager.OpenScene(path);
            var player=Object.FindFirstObjectByType<PlayerController>();
            var level=Object.FindFirstObjectByType<LevelBuilder>();
            var checkpoint=Object.FindFirstObjectByType<Checkpoint>();
            var goal=Object.FindFirstObjectByType<GoalBeacon>();
            var gems=Object.FindObjectsByType<Collectible>(FindObjectsSortMode.None);
            var enemies=Object.FindObjectsByType<Hazard>(FindObjectsSortMode.None);
            int errors=0;
            if (player==null){Debug.LogError("Missing Kip player");errors++;}
            if (level==null){Debug.LogError("Missing level hierarchy");errors++;}
            if (checkpoint==null){Debug.LogError("Missing checkpoint");errors++;}
            if (goal==null){Debug.LogError("Missing beacon goal");errors++;}
            if (gems.Length<1){Debug.LogError("Missing collectibles");errors++;}
            if (enemies.Length<2){Debug.LogError("Missing hazards");errors++;}
            if (AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Art/Hero/kip_idle_0.png")==null)
            {Debug.LogError("Sprites were not imported as Sprite assets");errors++;}
            if (EditorBuildSettings.scenes.Length==0){Debug.LogError("Build scene list is empty");errors++;}
            if (errors==0)
                Debug.Log("Emberline scene check passed: " + gems.Length + " sparks, " +
                    enemies.Length+" hazard objects, checkpoint, finish and Kip present. Run a real gameplay playtest next.");
            else Debug.LogError("Emberline scene check found "+errors+" issue(s). See Console.");
        }
    }
}
