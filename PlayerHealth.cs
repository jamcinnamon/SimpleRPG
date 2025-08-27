
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Tooltip("Maximum health of the player.")]
    public int maxHealth = 100;

    [Tooltip("Current health of the player.")]
    [SerializeField]
    private int currentHealth;

    [Tooltip("Reference to the HealthUI script.")]
    public HealthUI healthUI;

    [Tooltip("Event to trigger when the player takes damage.")]
    public UnityEvent<int> OnHealthChanged;

    [Tooltip("Event to trigger when the player dies.")]
    public UnityEvent OnPlayerDie;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void Start()
    {
        currentHealth = maxHealth;
        if (healthUI != null)
        {
            healthUI.SetMaxHealth(maxHealth);
        }
        OnHealthChanged?.Invoke(currentHealth);
    }

    /// <summary>
    /// Decreases the player's health by the given amount.
    /// </summary>
    /// <param name="damageAmount">The amount of damage to take.</param>
    public void TakeDamage(int damageAmount)
    {
        if (currentHealth <= 0)
        {
            return;
        }

        currentHealth -= damageAmount;
        if (healthUI != null)
        {
            healthUI.SetHealth(currentHealth);
        }
        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // Flash red to indicate damage
            if (spriteRenderer != null)
            {
                StartCoroutine(FlashRed());
            }
        }
    }

    /// <summary>
    /// Increases the player's health by the given amount.
    /// </summary>
    /// <param name="healAmount">The amount of health to restore.</param>
    public void Heal(int healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        if (healthUI != null)
        {
            healthUI.SetHealth(currentHealth);
        }
        OnHealthChanged?.Invoke(currentHealth);
    }

    /// <summary>
    /// Handles the player's death.
    /// </summary>
    private void Die()
    {
        Debug.Log("Player has died.");
        OnPlayerDie?.Invoke();

        // For example, you might want to destroy the player object
        // or trigger a game over screen.
        Destroy(gameObject);
    }

    /// <summary>
    /// Coroutine to make the player flash red briefly.
    /// </summary>
    private System.Collections.IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = originalColor;
    }

    // Example of how to use the health script from another script
    // (e.g., an enemy script)
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Assuming the enemy has a script that defines its damage
            TakeDamage(10);
        }
    }
}
