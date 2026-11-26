using System.Collections.Generic;
using UnityEngine;

namespace Emberline
{
    public static class SpriteBank
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        private static Sprite fallback;
        public static Sprite Get(string path)
        {
            Sprite sprite;
            if (Cache.TryGetValue(path, out sprite)) return sprite;
            sprite = Resources.Load<Sprite>("Art/" + path);
            if (sprite == null)
            {
                if (fallback == null)
                {
                    var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                    tex.SetPixel(0, 0, Color.white);
                    tex.filterMode = FilterMode.Point;
                    tex.Apply();
                    fallback = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(.5f, .5f), 1f);
                }
                Debug.LogWarning("Missing game sprite: Resources/Art/" + path);
                sprite = fallback;
            }
            Cache[path] = sprite;
            return sprite;
        }
        public static SpriteRenderer Attach(GameObject obj, string path, int order = 0)
        {
            var sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = Get(path);
            sr.sortingOrder = order;
            return sr;
        }
    }
}
