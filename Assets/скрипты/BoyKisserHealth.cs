
using UnityEngine;

public class BoykisserHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [Min(1)]
    public int maxHealth = 5;

    private int currentHealth;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        Debug.Log(
            gameObject.name + " получил любовь! HP: " +
            currentHealth + "/" + maxHealth
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        Debug.Log("БОЙКИССЕР ПОБЕЖДЁН ЛЮБОВЬЮ ❤️");

        Destroy(gameObject);
    }
}
