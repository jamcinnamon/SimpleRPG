
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("References")]
    public Transform player; // Reference to the player's transform

    [Header("Settings")]
    public float speed = 2.0f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // It's good practice to set gravity to 0 for top-down 2D games
        rb.gravityScale = 0;
    }

    void FixedUpdate()
    {
        // Check if the player reference is set
        if (player != null)
        {
            // Calculate the direction from the enemy to the player
            Vector2 direction = (player.position - transform.position).normalized;

            // Set the velocity of the Rigidbody2D to move the enemy
            rb.velocity = direction * speed;
        }
        else
        {
            // Stop moving if there is no target
            rb.velocity = Vector2.zero;
        }
    }
}
