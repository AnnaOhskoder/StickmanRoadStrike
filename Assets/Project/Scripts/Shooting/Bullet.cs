using UnityEngine;
using System;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 25f;
    [SerializeField] private float lifeTime = 2f;
    [SerializeField] private int damage = 10;

    private float timer;
    private Action<Bullet> onReturnToPool;

    // Метод для ініціалізації кулі при виході з пулу
    public void Init(Action<Bullet> returnAction)
    {
        this.onReturnToPool = returnAction;
        this.timer = this.lifeTime;
    }

    private void Update()
    {
        this.transform.position += this.transform.forward * speed * Time.deltaTime;

        this.timer -= Time.deltaTime;
        if (this.timer <= 0)
        {
            this.ReturnToPool();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Шукаємо інтерфейс, а не конкретний клас Health
        if (other.TryGetComponent(out IDamageable damageable))
        {
            damageable.TakeDamage(this.damage);
        }

        this.ReturnToPool();
    }

    private void ReturnToPool()
    {
        this.onReturnToPool?.Invoke(this);
    }
}