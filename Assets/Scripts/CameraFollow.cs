using UnityEngine;

namespace Emberline
{
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public float levelWidth = 238f;
        public Vector3 ShakeOffset { get; set; }
        private Camera cam;
        private void Awake() { cam = GetComponent<Camera>(); }
        public void Snap()
        {
            if (target == null) return;
            float halfWidth = cam.orthographicSize * cam.aspect;
            float x = Mathf.Clamp(target.position.x + 2.5f, halfWidth, Mathf.Max(halfWidth, levelWidth - halfWidth));
            transform.position = new Vector3(x, 2.15f, -10f);
        }
        private void LateUpdate()
        {
            if (target == null) return;
            float halfWidth = cam.orthographicSize * cam.aspect;
            float lookahead = Mathf.Clamp(target.position.x + GameInput.Move * 2.2f, halfWidth,
                Mathf.Max(halfWidth, levelWidth - halfWidth));
            Vector3 goal = new Vector3(lookahead, 2.15f, -10f);
            transform.position = Vector3.Lerp(transform.position, goal,
                1f - Mathf.Exp(-6.5f * Time.unscaledDeltaTime)) + ShakeOffset;
        }
    }
}
