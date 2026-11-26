using UnityEngine;

namespace Emberline
{
    [RequireComponent(typeof(Collider2D))]
    public class Hazard : MonoBehaviour
    {
        [SerializeField] private bool moving;
        [SerializeField] private float patrolDistance = 3f;
        [SerializeField] private float patrolSpeed = 1.35f;
        private Vector3 home;
        private SpriteRenderer sr;
        [SerializeField] private float phase;
        public void Initialize(bool patrol, float distance, float speed, float timeOffset)
        {
            moving = patrol; patrolDistance = distance; patrolSpeed = speed; phase = timeOffset;
            home = transform.position;
            sr = GetComponent<SpriteRenderer>();
        }
        private void Start()
        {
            home = transform.position;
            sr = GetComponent<SpriteRenderer>();
        }
        private void Update()
        {
            if (!moving || !GameDirector.Instance || !GameDirector.Instance.IsPlaying) return;
            float t = Time.time * patrolSpeed + phase;
            float v = Mathf.Sin(t);
            transform.position = home + new Vector3(v * patrolDistance, .23f * Mathf.Cos(t * 1.4f), 0f);
            sr.flipX = Mathf.Cos(t) < 0f;
            sr.sprite = SpriteBank.Get("Enemies/sentinel_" + (Mathf.FloorToInt(Time.time * 7f) % 4));
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerController>();
            if (player != null) player.TakeDamage();
        }
        private void OnTriggerStay2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerController>();
            if (player != null) player.TakeDamage();
        }
    }
}
