using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpPower = 5f;
    private Rigidbody2D rb;
    private InputAction moveAction;
    private InputAction jumpButton;
    private Vector2 moveInput;

    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddBinding("<Gamepad>/rightStick");

        jumpButton = new InputAction("jump", InputActionType.Button);
        jumpButton.AddBinding("<Keyboard>/w");
        jumpButton.AddBinding("<Keyboard>/space");
    }

    private void OnEnable()
    {
        moveAction.Enable();
        jumpButton.Enable();
    }
    private void OnDisable()
    {
        moveAction.Disable();
        jumpButton.Disable();
    }

    private void Update()
    {
        moveInput = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;

        // if (jumpButton.WasPressedThisFrame())
        // {
        //     rb.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        // }
    }
}