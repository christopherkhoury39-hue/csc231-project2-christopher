using UnityEngine;

namespace Emberline
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class Collectible : MonoBehaviour
    {
        private SpriteRenderer sr;
        private Vector3 home;
        [SerializeField] private float offset;
        private int frame = -1;
        public void Initialize(float phase)
        {
            offset = phase;
            home = transform.position;
            sr = GetComponent<SpriteRenderer>();
            var trigger = GetComponent<CircleCollider2D>();
            trigger.isTrigger = true; trigger.radius = .46f;
        }
        private void Start()
        {
            if (sr == null) sr = GetComponent<SpriteRenderer>();
            home = transform.position;
        }
        private void Update()
        {
            transform.position = home + Vector3.up * (.12f * Mathf.Sin(Time.time * 3.2f + offset));
            int next = Mathf.FloorToInt((Time.time + offset) * 7f) % 4;
            if (next != frame) { frame = next; sr.sprite = SpriteBank.Get("Props/spark_" + frame); }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerController>() == null || !GameDirector.Instance.IsPlaying) return;
            GameDirector.Instance.CollectSpark();
            AudioManager.Instance.PlayCollect();
            VFXController.Instance.Burst(transform.position, new Color(1f,.83f,.40f), 12, 2.5f);
            Destroy(gameObject);
        }
    }
}
