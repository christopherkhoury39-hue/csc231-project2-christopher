using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Emberline
{
    /// <summary>Keyboard and gamepad controls, compatible with Unity's new Input System.</summary>
    public static class GameInput
    {
        public static float Move
        {
            get
            {
                float x = 0f;
#if ENABLE_INPUT_SYSTEM
                if (Keyboard.current != null)
                {
                    if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) x -= 1f;
                    if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) x += 1f;
                }
                if (Gamepad.current != null)
                {
                    float gx = Gamepad.current.leftStick.ReadValue().x;
                    if (Mathf.Abs(gx) > 0.2f) x = gx;
                }
#elif ENABLE_LEGACY_INPUT_MANAGER
                x = Input.GetAxisRaw("Horizontal");
#endif
                return Mathf.Clamp(x, -1f, 1f);
            }
        }
        public static bool JumpPressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return (Keyboard.current != null &&
                    (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame || Keyboard.current.upArrowKey.wasPressedThisFrame)) ||
                    (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
#elif ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);
#else
                return false;
#endif
            }
        }
        public static bool JumpHeld
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return (Keyboard.current != null && (Keyboard.current.spaceKey.isPressed || Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)) ||
                    (Gamepad.current != null && Gamepad.current.buttonSouth.isPressed);
#elif ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
#else
                return false;
#endif
            }
        }
        public static bool PausePressed
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return (Keyboard.current != null && (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame)) ||
                    (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
#elif ENABLE_LEGACY_INPUT_MANAGER
                return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
#else
                return false;
#endif
            }
        }
    }
}
