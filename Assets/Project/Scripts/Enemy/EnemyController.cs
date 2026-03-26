using UnityEngine;
using VContainer;

[RequireComponent(typeof(EnemyMovement))]
[RequireComponent(typeof(Health))]
public class EnemyController : MonoBehaviour
{
    private EnemyMovement movement;
    private Health health;
    private bool isDead;
    private WalletManager wallet;

    [Inject]
    public void Construct(WalletManager wallet)
    {
        this.wallet = wallet;
    }

    private void Awake()
    {
        this.movement = GetComponent<EnemyMovement>();
        this.health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        this.health.OnDied += HandleDeath;
    }

    private void OnDisable()
    {
        this.health.OnDied -= HandleDeath;
    }

    private void HandleDeath()
    {
        if (this.isDead) return;

        this.isDead = true;

        this.wallet.AddMoney(10);

        this.movement.StopMovement();
        this.movement.enabled = false;

        if (TryGetComponent(out Collider col)) col.enabled = false;

        this.health.TakeDamage(20);
       
    }

   

    private void OnTriggerEnter(Collider other)
    {
        if (this.isDead) return;

        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent(out IDamageable playerHealth))
            {
                playerHealth.TakeDamage(10); 
                this.HandleDeath();
            }
        }
    }
}