using System.Collections.Generic;
using UnityEngine;

namespace Emberline
{
    public class ParallaxBackground : MonoBehaviour
    {
        private class Strip { public Transform transform; public float origin; public float parallax; }
        private readonly List<Strip> strips = new List<Strip>();
        private Camera cam;
        public void Initialize(Camera camera)
        {
            cam = camera;
            float[] factors = { .08f, .19f, .34f };
            for (int l = 0; l < 3; l++)
            {
                Sprite sprite = SpriteBank.Get("Background/layer_" + l);
                float width = sprite.bounds.size.x;
                // 20 copies cover the entire stage at all camera positions.
                for (int i = -2; i < 20; i++)
                {
                    var go = new GameObject("Parallax_" + l + "_" + i);
                    go.transform.SetParent(transform);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = sprite;
                    sr.sortingOrder = -100 + l * 10;
                    go.transform.position = new Vector3(i * width, 2.4f - l * .45f, 0f);
                    strips.Add(new Strip { transform = go.transform, origin = i * width, parallax = factors[l] });
                }
            }
        }
        private void LateUpdate()
        {
            if (cam == null) return;
            float x = cam.transform.position.x;
            foreach (var strip in strips)
            {
                Vector3 pos = strip.transform.position;
                pos.x = strip.origin + x * (1f - strip.parallax);
                strip.transform.position = pos;
            }
        }
    }
}
