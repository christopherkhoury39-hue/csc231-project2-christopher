using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Emberline
{
    /// <summary>Responsive title, HUD, pause, game-over and victory menus built with uGUI.</summary>
    public class GameUI : MonoBehaviour
    {
        private Canvas canvas;
        private Font font;
        private GameObject title, hud, pause, gameOver, win;
        private Text hpLabel, sparkLabel, distanceLabel, hintLabel, winStats, musicLabel, pauseMusicLabel;
        private float hintTimeout;
        private Color ink = new Color(.055f,.087f,.16f,1f);
        private Color gold = new Color(1f,.83f,.49f,1f);
        private Color aqua = new Color(.40f,.94f,.84f,1f);
        private Color mist = new Color(.72f,.83f,.89f,1f);

        public void Initialize()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null) font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            if (font == null) Debug.LogError("No built-in font: assign a font to GameUI for text rendering.");
            var go=new GameObject("Game Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            go.transform.SetParent(transform);
            canvas=go.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder=500;
            var scaler=go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1600,900);
            scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight=.5f;
            SetupEventSystem();
            BuildHUD();BuildTitle();BuildPause();BuildGameOver();BuildWin();
            ShowTitle();
        }
        private void SetupEventSystem()
        {
            if (EventSystem.current != null) return;
            GameObject e=new GameObject("UI Event System");
            e.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            var module=e.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
#elif ENABLE_LEGACY_INPUT_MANAGER
            e.AddComponent<StandaloneInputModule>();
#else
            Debug.LogWarning("No input backend was enabled. UI buttons require an input module.");
#endif
        }
        private RectTransform Rect(GameObject obj,Vector2 anchorMin,Vector2 anchorMax,
            Vector2 pivot,Vector2 anchored,Vector2 size)
        {
            var r=obj.GetComponent<RectTransform>();
            r.anchorMin=anchorMin;r.anchorMax=anchorMax;r.pivot=pivot;
            r.anchoredPosition=anchored;r.sizeDelta=size;return r;
        }
        private GameObject Panel(string name,Transform parent,Color color)
        {
            var p=new GameObject(name,typeof(RectTransform),typeof(Image));
            p.transform.SetParent(parent,false);
            Rect(p,Vector2.zero,Vector2.one,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            p.GetComponent<Image>().color=color;
            return p;
        }
        private GameObject Box(string name,Transform parent,Vector2 anchor,Vector2 pos,Vector2 size,Color color)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Image));
            go.transform.SetParent(parent,false);
            Rect(go,anchor,anchor,new Vector2(.5f,.5f),pos,size);
            go.GetComponent<Image>().color=color;
            return go;
        }
        private Text Label(string name,Transform parent,string value,int size,Vector2 anchor,Vector2 pos,
            Vector2 dims,Color color,TextAnchor align=TextAnchor.MiddleCenter,FontStyle style=FontStyle.Normal)
        {
            var go=new GameObject(name,typeof(RectTransform),typeof(Text));
            go.transform.SetParent(parent,false);
            Rect(go,anchor,anchor,new Vector2(.5f,.5f),pos,dims);
            var t=go.GetComponent<Text>();t.font=font;t.text=value;t.fontSize=size;t.color=color;
            t.alignment=align;t.fontStyle=style;t.raycastTarget=false;
            t.horizontalOverflow=HorizontalWrapMode.Wrap;
            t.verticalOverflow=VerticalWrapMode.Truncate;
            return t;
        }
        private Button ButtonAt(Transform parent,string text,Vector2 pos,Action callback,Color? tint=null)
        {
            var go=Box("Button - "+text,parent,new Vector2(.5f,.5f),pos,new Vector2(355,62),tint ?? new Color(.12f,.30f,.38f,1));
            var b=go.AddComponent<Button>();
            var colors=b.colors;
            colors.normalColor=Color.white;
            colors.highlightedColor=new Color(1.18f,1.18f,1.18f,1f);
            colors.pressedColor=new Color(.77f,.86f,.88f,1);
            colors.selectedColor=new Color(1f,1f,1f,1f);
            colors.fadeDuration=.08f;
            b.colors=colors;
            Label("Text",go.transform,text,25,new Vector2(.5f,.5f),Vector2.zero,new Vector2(330,50),
                new Color(.98f,.96f,.85f),TextAnchor.MiddleCenter,FontStyle.Bold);
            b.onClick.AddListener(()=>callback());
            return b;
        }
        private void Decorate(Transform root,string kicker,string heading,string description)
        {
            Box("Golden line",root,new Vector2(.5f,.5f),new Vector2(0,190),new Vector2(355,3),gold);
            Label("Kicker",root,kicker,21,new Vector2(.5f,.5f),new Vector2(0,300),new Vector2(880,50),aqua);
            Label("Heading",root,heading,55,new Vector2(.5f,.5f),new Vector2(0,223),new Vector2(1050,98),gold,
                TextAnchor.MiddleCenter,FontStyle.Bold);
            Label("Description",root,description,21,new Vector2(.5f,.5f),new Vector2(0,133),
                new Vector2(940,90),mist);
        }
        private void BuildTitle()
        {
            title=Panel("TITLE SCREEN",canvas.transform,new Color(.045f,.072f,.14f,.98f));
            Label("Overline",title.transform,"AN ORIGINAL PIXEL-ART ADVENTURE",21,
                new Vector2(.5f,.5f),new Vector2(0,305),new Vector2(800,50),aqua);
            Label("Game logo",title.transform,"E M B E R L I N E",75,
                new Vector2(.5f,.5f),new Vector2(0,217),new Vector2(1320,100),gold,
                TextAnchor.MiddleCenter,FontStyle.Bold);
            Label("Subtitle",title.transform,"T H E   L A S T   B E A C O N",27,
                new Vector2(.5f,.5f),new Vector2(0,154),new Vector2(780,48),aqua);
            Label("Pitch",title.transform,"Help Kip relight the final beacon across the broken skyway.",23,
                new Vector2(.5f,.5f),new Vector2(0,75),new Vector2(950,65),mist);
            ButtonAt(title.transform,"START LEVEL 1",new Vector2(0,-30),()=>GameDirector.Instance.StartLevel());
            ButtonAt(title.transform,"HOW TO PLAY",new Vector2(0,-105),()=>{
                GameDirector.Instance.StartLevel();
                ShowHint("A / D or arrow keys: move  •  SPACE: jump  •  SPACE again: aerial boost  •  ESC: pause",8f);
            });
            ButtonAt(title.transform,"QUIT GAME",new Vector2(0,-180),()=>GameDirector.Instance.Quit(),new Color(.19f,.22f,.31f));
            Label("Footer",title.transform,"CSC231  •  PROJECT 2 MVP  •  2026",16,new Vector2(.5f,.5f),
                new Vector2(0,-342),new Vector2(780,33),new Color(.50f,.65f,.72f));
        }
        private void BuildHUD()
        {
            hud=Panel("GAME HUD",canvas.transform,Color.clear);
            hud.GetComponent<Image>().raycastTarget=false;
            Box("Left HUD backdrop",hud.transform,new Vector2(0,1),new Vector2(225,-51),
                new Vector2(420,81),new Color(.055f,.087f,.16f,.83f));
            hpLabel=Label("Energy",hud.transform,"ENERGY  3 / 3",27,new Vector2(0,1),
                new Vector2(127,-52),new Vector2(217,45),gold,TextAnchor.MiddleLeft,FontStyle.Bold);
            sparkLabel=Label("Sparks",hud.transform,"SPARKS  0 / 40",24,new Vector2(0,1),
                new Vector2(325,-52),new Vector2(222,45),aqua,TextAnchor.MiddleLeft,FontStyle.Bold);
            Box("Right HUD backdrop",hud.transform,new Vector2(1,1),new Vector2(-157,-51),
                new Vector2(280,81),new Color(.055f,.087f,.16f,.83f));
            distanceLabel=Label("Distance",hud.transform,"BEACON  0%",24,new Vector2(1,1),
                new Vector2(-157,-51),new Vector2(265,53),gold,TextAnchor.MiddleCenter,FontStyle.Bold);
            var bar=Box("Hint backing",hud.transform,new Vector2(.5f,1),new Vector2(0,-128),
                new Vector2(820,54),new Color(.035f,.11f,.18f,.87f));
            hintLabel=Label("Tutorial hint",bar.transform,"",24,new Vector2(.5f,.5f),
                Vector2.zero,new Vector2(810,48),aqua,TextAnchor.MiddleCenter,FontStyle.Bold);
            bar.SetActive(false);
        }
        private void BuildPause()
        {
            pause=Panel("PAUSE SCREEN",canvas.transform,new Color(.038f,.061f,.12f,.93f));
            Decorate(pause.transform,"THE SKYWAY IS WAITING","PAUSED","Take a break — Kip will be right here.");
            ButtonAt(pause.transform,"RESUME",new Vector2(0,40),()=>GameDirector.Instance.ResumeLevel());
            ButtonAt(pause.transform,"RESTART LEVEL",new Vector2(0,-35),()=>GameDirector.Instance.RestartLevel());
            pauseMusicLabel=ButtonAt(pause.transform,"MUSIC: ON",new Vector2(0,-110),ToggleAudio,
                new Color(.20f,.26f,.33f)).GetComponentInChildren<Text>();
            ButtonAt(pause.transform,"QUIT TO TITLE",new Vector2(0,-185),()=>GameDirector.Instance.RestartLevel(),
                new Color(.20f,.26f,.33f));
        }
        private void BuildGameOver()
        {
            gameOver=Panel("GAME OVER SCREEN",canvas.transform,new Color(.06f,.055f,.13f,.96f));
            Decorate(gameOver.transform,"DON'T LET THE LIGHT GO OUT","GAME OVER",
                "Kip's lantern has dimmed. The skyway is still waiting.");
            ButtonAt(gameOver.transform,"TRY AGAIN",new Vector2(0,-5),()=>GameDirector.Instance.RestartLevel());
            ButtonAt(gameOver.transform,"TITLE SCREEN",new Vector2(0,-90),()=>GameDirector.Instance.RestartLevel(),
                new Color(.21f,.25f,.33f));
        }
        private void BuildWin()
        {
            win=Panel("LEVEL COMPLETE SCREEN",canvas.transform,new Color(.042f,.09f,.145f,.97f));
            Decorate(win.transform,"THE SKY HAS A NEW SPARK","LEVEL COMPLETE!",
                "The Last Beacon shines again. Kip's journey has only begun.");
            winStats=Label("Final score",win.transform,"",27,new Vector2(.5f,.5f),
                new Vector2(0,45),new Vector2(900,65),gold,TextAnchor.MiddleCenter,FontStyle.Bold);
            ButtonAt(win.transform,"PLAY AGAIN",new Vector2(0,-65),()=>GameDirector.Instance.RestartLevel());
            ButtonAt(win.transform,"TITLE SCREEN",new Vector2(0,-144),()=>GameDirector.Instance.RestartLevel(),
                new Color(.20f,.25f,.33f));
            Label("Future",win.transform,"NEXT: THE SHATTERED OBSERVATORY  —  PROJECT 3",19,
                new Vector2(.5f,.5f),new Vector2(0,-287),new Vector2(900,38),aqua);
        }
        private void ToggleAudio()
        {
            AudioManager.Instance.ToggleMute();
            string s=AudioManager.Instance.Muted?"MUSIC: MUTED":"MUSIC: ON";
            if (pauseMusicLabel!=null) pauseMusicLabel.text=s;
            if (musicLabel!=null) musicLabel.text=s;
        }
        private void ShowOnly(GameObject screen)
        {
            title.SetActive(screen==title);
            pause.SetActive(screen==pause);
            gameOver.SetActive(screen==gameOver);
            win.SetActive(screen==win);
            hud.SetActive(screen==null || screen==pause);
        }
        public void ShowTitle(){ShowOnly(title);}
        public void ShowPlaying(){ShowOnly(null);}
        public void ShowPause(){ShowOnly(pause);}
        public void ShowGameOver(){ShowOnly(gameOver);}
        public void ShowVictory(int collected,int total,float elapsed)
        {
            int minutes = Mathf.FloorToInt(elapsed / 60f);
            int seconds = Mathf.FloorToInt(elapsed % 60f);
            winStats.text="LIGHT SPARKS  "+collected+" / "+total+"     •     TIME  "+minutes.ToString("00")+":"+seconds.ToString("00");
            ShowOnly(win);
        }
        public void UpdateHUD(int hp,int sparks,int total,float progress)
        {
            hpLabel.text="ENERGY  "+hp+" / 3";
            sparkLabel.text="SPARKS  "+sparks+" / "+total;
            distanceLabel.text="BEACON  "+Mathf.RoundToInt(progress*100f)+"%";
        }
        public void ShowHint(string text,float duration=4.0f)
        {
            hintLabel.text=text;
            hintLabel.transform.parent.gameObject.SetActive(true);
            hintTimeout=duration;
        }
        private void Update()
        {
            if (hintTimeout<=0f)return;
            hintTimeout-=Time.unscaledDeltaTime;
            if (hintTimeout<=0f && hintLabel!=null)
                hintLabel.transform.parent.gameObject.SetActive(false);
        }
    }
}
