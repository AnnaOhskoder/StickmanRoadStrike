using UnityEngine;
using System;

public class Health : MonoBehaviour, IDamageable
{
    [Header("Settings")]
    [SerializeField] private int maxHealth = 100;

    [Header("VFX")]
    [SerializeField] private ParticleSystem deathEffectPrefab; 

    [SerializeField] private int currentHealth;
    public int CurrentHealth => currentHealth;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    private bool isDead;

    private void Awake()
    {
        this.currentHealth = this.maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (this.isDead) return;

        this.currentHealth -= damage;
        this.OnHealthChanged?.Invoke(this.currentHealth, this.maxHealth);

        if (this.currentHealth <= 0)
        {
            this.Die();
        }
    }

    private void Die()
    {
        if (this.isDead) return;
        this.isDead = true;

        this.OnDied?.Invoke();
        if (!CompareTag("Player"))
        {
            if (this.deathEffectPrefab != null)
            {
                ParticleSystem effect = Instantiate(this.deathEffectPrefab, transform.position + Vector3.up, Quaternion.identity);

                effect.Play();

                Destroy(effect.gameObject, 2f);
            }

            Destroy(this.gameObject, 0.1f);
        }
    }
}