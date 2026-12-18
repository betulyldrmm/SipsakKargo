using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace SipsakKargo.V34
{
public static class KargoInput
{
    public static float Gas
    {
        get {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k == null ? 0 : ((k.wKey.isPressed || k.upArrowKey.isPressed) ? 1 : 0) - ((k.sKey.isPressed || k.downArrowKey.isPressed) ? 1 : 0);
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetAxisRaw("Vertical");
#else
            return 0;
#endif
        }
    }
    public static float Turn
    {
        get {
#if ENABLE_INPUT_SYSTEM
            var k = Keyboard.current;
            return k == null ? 0 : ((k.dKey.isPressed || k.rightArrowKey.isPressed) ? 1 : 0) - ((k.aKey.isPressed || k.leftArrowKey.isPressed) ? 1 : 0);
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetAxisRaw("Horizontal");
#else
            return 0;
#endif
        }
    }
    public static bool Brake {
        get {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current?.spaceKey.isPressed ?? false;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKey(KeyCode.Space);
#else
            return false;
#endif
        }
    }
    public static bool Interact {
        get {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current?.eKey.wasPressedThisFrame ?? false;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.E);
#else
            return false;
#endif
        }
    }
    public static bool Pause {
        get {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current?.escapeKey.wasPressedThisFrame ?? false;
#elif ENABLE_LEGACY_INPUT_MANAGER
            return Input.GetKeyDown(KeyCode.Escape);
#else
            return false;
#endif
        }
    }
}

}
