using System.Collections.Generic;
using UnityEngine;

namespace Emberline
{
    public class VFXController : MonoBehaviour
    {
        public static VFXController Instance { get; private set; }
        private readonly List<Particle> particles = new List<Particle>();
        private Sprite particleSprite;
        private CameraFollow cameraFollow;
        private float shakeTime, shakeAmount;
        private struct Particle
        {
            public GameObject go;
            public Vector3 velocity;
            public float remaining, life;
            public Color color;
        }
        private void Awake()
        {
            Instance = this;
            var tex = new Texture2D(3, 3, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color[] colors = new Color[9];
            for (int i = 0; i < colors.Length; i++) colors[i] = Color.white;
            tex.SetPixels(colors); tex.Apply();
            particleSprite = Sprite.Create(tex, new Rect(0, 0, 3, 3), new Vector2(.5f,.5f), 12f);
            cameraFollow = Camera.main.GetComponent<CameraFollow>();
        }
        public void Shake(float duration, float intensity)
        {
            shakeTime = Mathf.Max(duration, shakeTime);
            shakeAmount = Mathf.Max(intensity, shakeAmount);
        }
        public void Burst(Vector3 pos, Color color, int count, float speed)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float strength = Random.Range(.35f, 1f) * speed;
                var go = new GameObject("DustSpark");
                go.transform.SetParent(transform);
                go.transform.position = pos;
                float size = Random.Range(.5f, 1.6f);
                go.transform.localScale = Vector3.one * size;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = particleSprite; sr.color = color; sr.sortingOrder = 30;
                float life = Random.Range(.28f, .64f);
                particles.Add(new Particle { go=go, velocity=new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0f)*strength,
                    life=life, remaining=life, color=color });
            }
        }
        private void Update()
        {
            for (int i = particles.Count - 1; i >= 0; i--)
            {
                Particle p = particles[i];
                if (p.go == null) { particles.RemoveAt(i); continue; }
                p.remaining -= Time.deltaTime;
                if (p.remaining <= 0f)
                {
                    Destroy(p.go); particles.RemoveAt(i); continue;
                }
                p.velocity.y -= 5.6f * Time.deltaTime;
                p.go.transform.position += p.velocity * Time.deltaTime;
                p.go.GetComponent<SpriteRenderer>().color = new Color(p.color.r,p.color.g,p.color.b,p.remaining / p.life);
                particles[i] = p;
            }
        }
        private void LateUpdate()
        {
            if (cameraFollow == null) return;
            if (shakeTime > 0f)
            {
                shakeTime -= Time.unscaledDeltaTime;
                cameraFollow.ShakeOffset = Random.insideUnitCircle * shakeAmount;
                shakeAmount = Mathf.MoveTowards(shakeAmount,0f,Time.unscaledDeltaTime * 1.35f);
            }
            else { cameraFollow.ShakeOffset = Vector3.zero; shakeAmount = 0f; }
        }
    }
}
