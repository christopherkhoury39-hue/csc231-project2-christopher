using UnityEngine;

namespace Emberline
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class PlayerVisuals : MonoBehaviour
    {
        private SpriteRenderer sr;
        private float frameClock;
        private string current = "";
        private int frame;
        private float flashTimer;
        private readonly int[] counts = { 4, 6, 2, 2, 3 };
        private readonly string[] states = { "idle", "run", "jump", "fall", "hurt" };
        public void Initialize() { sr = GetComponent<SpriteRenderer>(); Set("idle"); }
        public void Face(float move)
        {
            if (Mathf.Abs(move) > 0.15f) sr.flipX = move < 0f;
        }
        public void HurtFlash() { flashTimer = 0.70f; Set("hurt"); }
        private void Set(string next)
        {
            if (current == next) return;
            current = next; frame = 0; frameClock = 0f;
            Apply();
        }
        private void Apply()
        {
            if (sr == null) return;
            sr.sprite = SpriteBank.Get("Hero/kip_" + current + "_" + frame);
        }
        public void Tick(bool grounded, float horizontalSpeed, float verticalSpeed)
        {
            if (sr == null) return;
            if (flashTimer > 0f)
            {
                flashTimer -= Time.deltaTime;
                sr.color = (Mathf.FloorToInt(flashTimer * 16f) % 2 == 0)
                    ? new Color(1f,.58f,.61f,1f) : Color.white;
            }
            else sr.color = Color.white;
            string next;
            if (flashTimer > .40f) next = "hurt";
            else if (!grounded) next = verticalSpeed >= -.30f ? "jump" : "fall";
            else next = Mathf.Abs(horizontalSpeed) > .55f ? "run" : "idle";
            Set(next);
            frameClock += Time.deltaTime;
            float framePeriod = current == "run" ? .095f : (current == "idle" ? .27f : .15f);
            if (frameClock >= framePeriod)
            {
                frameClock -= framePeriod;
                int count = 1;
                for (int i = 0; i < states.Length; i++) if (states[i] == current) count = counts[i];
                frame = (frame + 1) % count;
                Apply();
            }
        }
    }
}
