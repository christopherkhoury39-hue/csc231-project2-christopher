using UnityEngine;

namespace Emberline
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(PlayerVisuals))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Game Feel")]
        [SerializeField] private float runSpeed = 5.9f;
        [SerializeField] private float acceleration = 64f;
        [SerializeField] private float deceleration = 74f;
        [SerializeField] private float jumpSpeed = 12.5f;
        [SerializeField] private float aerialBoostSpeed = 11.7f;
        [SerializeField] private float coyoteSeconds = .12f;
        [SerializeField] private float jumpBufferSeconds = .14f;
        [SerializeField] private float maximumFallSpeed = 19f;

        private Rigidbody2D rb;
        private PlayerVisuals visual;
        private bool grounded, lastGrounded, extraJumpAvailable, groundJumpConsumed;
        private float coyoteTimer, bufferTimer, invulnerableTimer;
        private float direction;
        // Ground detector is just narrower than Kip's physical collider.
        // A slightly wider probe prevents false airborne readings at platform edges.
        private static readonly Vector2 GroundProbeOffset = new Vector2(0f, -.69f);
        private static readonly Vector2 GroundProbeSize = new Vector2(.64f, .12f);
        private const int GroundMask = 1 << 8; // Ground layer in ProjectSettings/TagManager.asset
        public bool IsGrounded { get { return grounded; } }

        private void Awake() { Initialize(); }
        public void Initialize()
        {
            rb = GetComponent<Rigidbody2D>(); visual = GetComponent<PlayerVisuals>();
            rb.gravityScale = 3.3f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
            var box = GetComponent<BoxCollider2D>();
            box.size = new Vector2(.69f, 1.32f);
            box.offset = new Vector2(0f, .01f);
            visual.Initialize();
            invulnerableTimer = 1f;
        }
        private void Update()
        {
            if (!GameDirector.Instance || !GameDirector.Instance.IsPlaying) return;
            direction = GameInput.Move;
            visual.Face(direction);
            if (GameInput.JumpPressed) bufferTimer = jumpBufferSeconds;
            else bufferTimer -= Time.deltaTime;
            if (invulnerableTimer > 0f) invulnerableTimer -= Time.deltaTime;
            visual.Tick(grounded, rb.linearVelocity.x, rb.linearVelocity.y);
            if (transform.position.y < -9f) TakeDamage();
        }
        private void FixedUpdate()
        {
            if (!GameDirector.Instance || !GameDirector.Instance.IsPlaying) return;
            grounded = Physics2D.OverlapBox(
                (Vector2)transform.position + GroundProbeOffset,
                GroundProbeSize, 0f, GroundMask) != null;
            if (grounded)
            {
                // Important: refresh jump state on *every* stable grounded frame.
                // A single missed 'just landed' transition must not permanently
                // lock normal jump / aerial boost while Kip is standing on the floor.
                // Do not reset while rising: the ground probe can overlap the floor
                // for a physics tick immediately after a jump launches.
                if (rb.linearVelocity.y <= .10f)
                {
                    groundJumpConsumed = false;
                    extraJumpAvailable = true;
                    coyoteTimer = coyoteSeconds;
                }
                if (!lastGrounded && rb.linearVelocity.y < -1f)
                {
                    AudioManager.Instance.PlayLand();
                    VFXController.Instance.Burst(transform.position + Vector3.down * .63f,
                        new Color(.60f,.86f,.80f), 9, 1.7f);
                    VFXController.Instance.Shake(.07f, .07f);
                }
            }
            else coyoteTimer -= Time.fixedDeltaTime;
            lastGrounded = grounded;

            if (bufferTimer > 0f)
            {
                if (!groundJumpConsumed && coyoteTimer > 0f)
                {
                    Launch(jumpSpeed, false);
                    coyoteTimer = 0f;
                    groundJumpConsumed = true;
                }
                else if (extraJumpAvailable)
                {
                    Launch(aerialBoostSpeed, true);
                    extraJumpAvailable = false;
                }
            }
            float target = direction * runSpeed;
            float rate = Mathf.Abs(target) > .05f ? acceleration : deceleration;
            float vx = Mathf.MoveTowards(rb.linearVelocity.x, target, rate * Time.fixedDeltaTime);
            float vy = Mathf.Max(rb.linearVelocity.y, -maximumFallSpeed);
            // Releasing jump early produces a controllable short hop.
            if (!GameInput.JumpHeld && vy > 0.7f) vy *= .90f;
            rb.linearVelocity = new Vector2(vx, vy);
        }
        private void Launch(float velocity, bool boosted)
        {
            bufferTimer = 0f;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, velocity);
            AudioManager.Instance.PlayJump(boosted);
            if (boosted)
            {
                VFXController.Instance.Burst(transform.position + Vector3.down * .45f,
                    new Color(.94f, .74f, .42f), 15, 2.3f);
                VFXController.Instance.Shake(.10f, .09f);
            }
            else VFXController.Instance.Burst(transform.position + Vector3.down * .56f,
                new Color(.41f, .87f, .81f), 6, 1f);
        }
        public void TakeDamage()
        {
            if (invulnerableTimer > 0f || GameDirector.Instance == null || !GameDirector.Instance.IsPlaying) return;
            invulnerableTimer = 1.3f;
            visual.HurtFlash();
            rb.linearVelocity = Vector2.zero;
            AudioManager.Instance.PlayHurt();
            VFXController.Instance.Shake(.24f, .26f);
            VFXController.Instance.Burst(transform.position,
                new Color(1f,.36f,.43f), 22, 3.0f);
            GameDirector.Instance.PlayerDamaged();
        }
        public void Teleport(Vector2 position)
        {
            rb.position = position;
            transform.position = position;
            rb.linearVelocity = Vector2.zero;
            invulnerableTimer = 1.4f;
            bufferTimer = 0f;
            coyoteTimer = 0f;
            extraJumpAvailable = true;
            grounded = false;
            lastGrounded = false;
            groundJumpConsumed = false;
        }
        // In Scene view, selecting Kip draws the exact area used for ground sensing.
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Application.isPlaying && grounded ? Color.green : Color.yellow;
            Gizmos.DrawWireCube(transform.position + new Vector3(GroundProbeOffset.x, GroundProbeOffset.y, 0f),
                new Vector3(GroundProbeSize.x, GroundProbeSize.y, 0f));
        }
        public void Stop() { rb.linearVelocity = Vector2.zero; rb.simulated = false; }
        public void Resume() { rb.simulated = true; }
    }
}
