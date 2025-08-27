
using UnityEngine;

/// <summary>
/// Handles the movement of the player in a 2D top-down perspective.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("The speed at which the player moves.")]
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 movementInput;

    /// <summary>
    /// Called when the script instance is being loaded.
    /// </summary>
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D component not found on the player. Please add one.");
        }
    }

    /// <summary>
    /// Called every frame.
    /// </summary>
    private void Update()
    {
        // Get input from the player
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right arrow keys
        float moveY = Input.GetAxisRaw("Vertical");   // W/S or Up/Down arrow keys

        movementInput = new Vector2(moveX, moveY).normalized;
    }

    /// <summary>
    /// Called at a fixed interval, used for physics calculations.
    /// </summary>
    private void FixedUpdate()
    {
        if (rb != null)
        {
            // Apply velocity to the Rigidbody2D to move the player
            rb.velocity = movementInput * moveSpeed;
        }
    }
}
