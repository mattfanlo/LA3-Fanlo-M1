using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    public float groundCheckDistance = 0.1f; // How far down to check for ground
    public LayerMask groundMask; // Which layers are considered ground

    [Header("Mouse Settings")]
    public float mouseSensitivity = 100f;

    [Header("References")]
    public Transform playerCamera; // Drag PlayerCamera here

    public Vector3 respawnPoint; // Where the player respawns


    public void Respawn()
    {
        // Reset velocity
        velocity = Vector3.zero;

        // Move player to respawn point
        controller.enabled = false; // disable controller to safely teleport
        transform.position = respawnPoint;
        controller.enabled = true;
    }
    public void SetCheckpoint(Vector3 newCheckpoint)

    {
        respawnPoint = newCheckpoint;

    }

    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation = 0f;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        respawnPoint = GameObject.Find("RespawnPlane").transform.position + Vector3.up * 2f;
    }

    void Update()
    {
        MovePlayer();
        LookAround();
    }

    void MovePlayer()
    {
        float horizontal = Input.GetAxis("Horizontal"); // A & D
        float vertical = Input.GetAxis("Vertical");     // W & S

        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        move = Vector3.ClampMagnitude(move, 1f); // Prevent faster diagonal movement
        controller.Move(move * moveSpeed * Time.deltaTime);

        // Ground check using a spherecast
        isGrounded = Physics.CheckSphere(transform.position - new Vector3(0, controller.height/2, 0), controller.radius + groundCheckDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Stick to ground
        }

        // Jump
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }


    void LookAround()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    // Optional: For debugging ground check (shows the sphere in the editor)
    void OnDrawGizmosSelected()
    {
        if (controller == null) return; //Avoid errors during edit mode.
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position - new Vector3(0, controller.height/2, 0), controller.radius + groundCheckDistance);
    }
}