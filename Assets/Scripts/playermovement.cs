using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class playermovement : MonoBehaviour
{   
    public Rigidbody rb;

    public float moveSpeed = 5f;

    private Vector3 _moveInput;

    public InputActionReference move;
    public float fallMultiplier = 2.5f;

    [Header("Mouse Look")]
    public InputActionReference look;
    public float mouseSensitivity = 0.2f;
    public Camera playerCamera;
    public float topClamp = 90f;
    public float bottomClamp = -90f;
    private float xRotation = 0f;
    [Header("Interaction Settings")]
    public float interactionDistance = 5f;
    public LayerMask interactionLayer;

    [Header("Jump Settings")]
    public InputActionReference jump;
    public float jumpValue = 5f;
    public LayerMask groundLayer;
    public float groundcheckDistance = 1.1f;
    public Transform groundCheck;

    public PlayerInput playerInput;
    private InputAction moveAction;
    private InputAction lookAction;
    private InputAction jumpAction;

    void Awake()
    {
        moveAction = playerInput.actions["Move"];
        lookAction = playerInput.actions["Look"];
        jumpAction = playerInput.actions["Jump"];
    }
    void Update()
    {   //Debug.Log("Raw Mouse Delta: " + Mouse.current.delta.ReadValue());

        // Getting the vector2 value from the look input action reference
        Vector2 lookInput = lookAction.ReadValue<Vector2>();
        //Debug.Log("Look Input: " + lookInput);
        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        // Rotating the camera up and down using mouse input
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, bottomClamp, topClamp);
        playerCamera.gameObject.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotating the player left and right using mouse input
        transform.Rotate(Vector3.up * mouseX);


        _moveInput = moveAction.ReadValue<Vector3>();
        if (IsGrounded())
        {
            Debug.Log("Player is grounded");
        }
    }
    private void FixedUpdate()
    {   
        if(rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }

        Vector3 _moveDirection = transform.right * _moveInput.x + transform.forward * _moveInput.z;
        _moveDirection.Normalize();
        rb.linearVelocity = new Vector3(_moveDirection.x * moveSpeed, rb.linearVelocity.y, _moveDirection.z * moveSpeed);

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, interactionDistance))
        {
            Debug.Log("Hit object: " + hit.collider.gameObject.name);
        }

        Debug.DrawRay(playerCamera.transform.position, playerCamera.transform.forward * interactionDistance, Color.green);
    }

    private void OnEnable()
    {
        jumpAction.started += Jump;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        jumpAction.started -= Jump;
    }


    private void Jump(InputAction.CallbackContext context)
    {   
        
        if (context.started && IsGrounded())
        {   Debug.Log("Jump pressed");
            rb.AddForce(Vector3.up * jumpValue, ForceMode.Impulse);
        }
    }
    public bool IsGrounded()
    {
        return Physics.CheckSphere(groundCheck.position, groundcheckDistance, groundLayer);
    }
    private void  OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundcheckDistance);
    }
 
}
