using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostHealth : MonoBehaviour
{
    [Header("Ghost Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private GameOverManager gameOverManager;

    private float currentHealth;
    public float CurrentHealth => currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        Debug.Log(gameObject.name + " took " + damage + " damage! Health remaining: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void SetHealth(float health)
    {
        currentHealth = health;
    }

    private void Die()
    {
        Debug.Log("GHOST DEFEATED! Calling ShowWin...");

        if (gameOverManager != null)
        {
            Debug.Log("GameOverManager found!");
            gameOverManager.ShowWin();
        }
        else
        {
            Debug.LogError("GameOverManager is NOT assigned!");
        }

        Destroy(gameObject);
    }
}