using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    public static event Action<int, Vector3> OnEnemyDied;

    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int coinReward = 10;
    [SerializeField] private bool destroyOnDeath = true;

    private int currentHealth;
    private bool isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
        isDead = false;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;

        OnEnemyDied?.Invoke(coinReward, transform.position);

        if (destroyOnDeath)
        {
            Destroy(gameObject);
        }
    }
}