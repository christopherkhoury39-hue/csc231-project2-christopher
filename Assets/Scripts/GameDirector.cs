using UnityEngine;
using UnityEngine.SceneManagement;

namespace Emberline
{
    /// <summary>Owns progression, health, checkpoint, timer, menus, and game reset.</summary>
    public class GameDirector : MonoBehaviour
    {
        public static GameDirector Instance { get; private set; }
        private enum Phase { Title, Playing, Paused, Lost, Won }
        private Phase phase;
        public bool IsPlaying { get { return phase == Phase.Playing; } }
        public const int MaxEnergy = 3;
        private int energy = MaxEnergy;
        private int sparks, totalSparks;
        private float elapsed;
        private Vector2 spawnPoint = new Vector2(3f,1.1f);
        private PlayerController player;
        private GameUI ui;
        private CameraFollow follower;
        private float hudClock;
        private int hintIndex;
        private readonly float[] hintPositions = { 4, 13, 37, 54, 79, 116, 140, 207, 228 };
        private readonly string[] hints = {
            "A / D or LEFT / RIGHT — RUN",
            "SPACE — JUMP OVER THE EMBER THORNS",
            "COLLECT GOLDEN LIGHT SPARKS ALONG THE ROUTE",
            "SPACE AGAIN IN MID-AIR — AERIAL BOOST!",
            "WATCH THE MOVING SENTINELS — TIME YOUR JUMPS",
            "LIGHT THE CHECKPOINT TO SAVE YOUR PROGRESS",
            "AERIAL BOOST HELPS CLEAR THE LONG GAPS",
            "THE LAST BEACON IS CLOSE — KEEP MOVING!",
            "STEP INTO THE BEACON TO COMPLETE LEVEL 1"
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureDirector()
        {
            if (FindFirstObjectByType<GameDirector>() == null)
                new GameObject("Game Director - Runtime Fallback").AddComponent<GameDirector>();
        }
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }
        private void Start()
        {
            Time.timeScale=1f;
            Camera camera=Camera.main;
            if (camera == null)
            {
                var go = new GameObject("Main Camera");go.tag="MainCamera";
                camera=go.AddComponent<Camera>();
                go.AddComponent<AudioListener>();
            }
            camera.orthographic=true; camera.orthographicSize=5.55f;
            camera.backgroundColor=new Color(.055f,.084f,.15f,1f);
            follower=camera.GetComponent<CameraFollow>();
            if (follower==null) follower=camera.gameObject.AddComponent<CameraFollow>();
            follower.levelWidth=LevelBuilder.EndX;
            LevelBuilder level=FindFirstObjectByType<LevelBuilder>();
            if (level==null) level=new GameObject("LEVEL 1 - Emberline Skyway").AddComponent<LevelBuilder>();
            player=level.GetComponentInChildren<PlayerController>();
            if (player==null) player=level.CreateLevel();
            totalSparks=level.GetComponentsInChildren<Collectible>().Length;
            follower.target=player.transform;follower.Snap();
            new GameObject("Visual Effects").AddComponent<VFXController>();
            new GameObject("Original Synth Audio").AddComponent<AudioManager>();
            var parallax=new GameObject("Parallax Twilight Sky").AddComponent<ParallaxBackground>();
            parallax.Initialize(camera);
            ui=new GameObject("Interface Controller").AddComponent<GameUI>();
            ui.Initialize();
            phase=Phase.Title;
            player.Stop();
            Time.timeScale=0f;
        }
        private void Update()
        {
            if (GameInput.PausePressed)
            {
                if (phase==Phase.Playing) PauseLevel();
                else if (phase==Phase.Paused) ResumeLevel();
            }
            if (phase!=Phase.Playing) return;
            elapsed+=Time.deltaTime;
            float x=player.transform.position.x;
            if (hintIndex < hintPositions.Length && x>=hintPositions[hintIndex])
            {
                ui.ShowHint(hints[hintIndex]);
                hintIndex++;
            }
            hudClock-=Time.deltaTime;
            if (hudClock<=0f) { hudClock=.09f; RefreshHUD(); }
        }
        private void RefreshHUD()
        {
            ui.UpdateHUD(energy,sparks,totalSparks,
                Mathf.Clamp01((player.transform.position.x-3f)/(234f-3f)));
        }
        public void StartLevel()
        {
            if (phase != Phase.Title) return;
            phase=Phase.Playing;
            player.Resume();
            player.Teleport(spawnPoint);
            Time.timeScale=1f;
            follower.Snap();
            ui.ShowPlaying();
            ui.ShowHint("HELP KIP REACH THE LAST BEACON  •  COLLECT LIGHT SPARKS!",4f);
            RefreshHUD();
        }
        public void CollectSpark() { sparks++;RefreshHUD(); }
        public void ActivateCheckpoint(Vector2 point)
        {
            spawnPoint=point;
            ui.ShowHint("CHECKPOINT ACTIVATED — YOUR NEW RESPAWN POINT",4f);
        }
        public void PlayerDamaged()
        {
            if (phase!=Phase.Playing) return;
            energy--;
            if (energy<=0)
            {
                phase=Phase.Lost;
                player.Stop();
                ui.ShowGameOver();
                Time.timeScale=0f;
            }
            else
            {
                player.Teleport(spawnPoint);
                follower.Snap();
                ui.ShowHint("LIGHT LOST!  "+energy+" ENERGY REMAINING",3f);
                RefreshHUD();
            }
        }
        public void CompleteLevel()
        {
            if (phase!=Phase.Playing) return;
            phase=Phase.Won;
            player.Stop();
            AudioManager.Instance.PlayWin();
            VFXController.Instance.Burst(player.transform.position + Vector3.up,
                new Color(1f,.78f,.32f),60,5.5f);
            ui.ShowVictory(sparks,totalSparks,elapsed);
            Time.timeScale=0f;
        }
        public void PauseLevel()
        {
            if (phase!=Phase.Playing) return;
            phase=Phase.Paused; Time.timeScale=0f; ui.ShowPause();
        }
        public void ResumeLevel()
        {
            if (phase!=Phase.Paused) return;
            phase=Phase.Playing; Time.timeScale=1f; ui.ShowPlaying();
        }
        public void RestartLevel()
        {
            Time.timeScale=1f;
            Scene current=SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.buildIndex>=0?current.buildIndex:0);
        }
        public void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying=false;
#else
            Application.Quit();
#endif
        }
        private void OnDestroy()
        {
            if (Instance==this) { Instance=null; Time.timeScale=1f; }
        }
    }
}
