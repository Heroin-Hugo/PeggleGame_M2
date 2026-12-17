using UnityEngine;
using UnityEngine.InputSystem;

public class InputScript : MonoBehaviour
{
    public static InputScript instance;
    public InputActionAsset asset;
    private InputActionMap map;
    public InputAction right;
    public InputAction left;
    public InputAction shoot;

    private void Awake()
    {
        if (instance != null && instance != this) Destroy(this);
        else instance = this;

        map = asset.actionMaps[0];

        right = map.FindAction("Right");
        left = map.FindAction("Left");
        shoot = map.FindAction("Shoot");

        left.Enable();
        right.Enable();
        shoot.Enable();
    }
}
