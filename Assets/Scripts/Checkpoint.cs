using UnityEngine;

namespace Emberline
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class Checkpoint : MonoBehaviour
    {
        [SerializeField] private Vector2 respawnPosition;
        public Vector2 RespawnPosition { get { return respawnPosition; } }
        private bool activated;
        private SpriteRenderer sr;
        public void Initialize(Vector2 respawn)
        {
            respawnPosition = respawn;
            sr = GetComponent<SpriteRenderer>();
            var col = GetComponent<BoxCollider2D>();
            col.isTrigger = true; col.size = new Vector2(.9f, 2f);
        }
        private void Start() { if (sr == null) sr = GetComponent<SpriteRenderer>(); }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (activated || other.GetComponent<PlayerController>() == null || !GameDirector.Instance.IsPlaying) return;
            activated = true;
            sr.sprite = SpriteBank.Get("Props/checkpoint_on");
            GameDirector.Instance.ActivateCheckpoint(RespawnPosition);
            AudioManager.Instance.PlayCheckpoint();
            VFXController.Instance.Burst(transform.position + Vector3.up * .50f,
                new Color(.31f, 1f, .84f), 24, 3f);
        }
    }
}
