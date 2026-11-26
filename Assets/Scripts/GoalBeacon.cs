using UnityEngine;

namespace Emberline
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class GoalBeacon : MonoBehaviour
    {
        private SpriteRenderer sr;
        private void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            var box = GetComponent<BoxCollider2D>(); box.isTrigger = true;
            box.size = new Vector2(1.4f, 2.6f);
        }
        private void Update()
        {
            if (sr != null) sr.sprite = SpriteBank.Get("Props/beacon_" + (Mathf.FloorToInt(Time.time * 3f) % 3));
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() != null && GameDirector.Instance.IsPlaying)
                GameDirector.Instance.CompleteLevel();
        }
    }
}
