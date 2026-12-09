using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    private Camera main_camera;
    [SerializeField] private InputActionAsset inputAsset;
    private InputActionMap gameplayMap;
    public InputAction clickAction;

    public bool CanDraw { get; private set; }
    public Pointer ActivePointer { get; private set; }

    private void Awake()
    {
        main_camera = Camera.main;
        gameplayMap = inputAsset.FindActionMap("Gameplay");
        clickAction = gameplayMap.FindAction("Click");
    }

    private void OnEnable()
    {
        clickAction.started += OnClick;
        clickAction.canceled += OnClick;
        gameplayMap.Enable();
    }

    private void OnDisable()
    {
        clickAction.started -= OnClick;
        clickAction.canceled -= OnClick;
        gameplayMap.Disable();
        CanDraw = false;
        ActivePointer = null;
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            ActivePointer = context.control.device as Pointer;
            if (ActivePointer == null)
            {
                // ensures that whatever device started the drawing, is the only one that can draw
                // prevents bug I had that would recognize mouse and change point location while drawing with pen
                Debug.LogError("The Click action was triggered by a device that is not a pointer.", this);
                CanDraw = false;
                return;
            }
            // would be used for on screen buttons, which I tested but decided not to use
            var rayHit = Physics2D.GetRayIntersection(
                main_camera.ScreenPointToRay(ActivePointer.position.ReadValue()));
            CanDraw = rayHit.collider == null;
        }
        else if (context.canceled)
        {
            CanDraw = false;
            ActivePointer = null;
        }
    }
}
