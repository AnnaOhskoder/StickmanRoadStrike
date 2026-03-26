using UnityEngine;
using UnityEngine.Pool;
using VContainer; // Додаємо для зв'язку з GameManager

public class Gun : MonoBehaviour
{
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private float fireRate = 0.2f;

    private IObjectPool<Bullet> bulletPool;
    private float timer;

    private GameManager gameManager;

    [Inject]
    public void Construct(GameManager gameManager)
    {
        this.gameManager = gameManager;
    }

    private void Awake()
    {
        this.bulletPool = new ObjectPool<Bullet>(
            createFunc: () => Instantiate(bulletPrefab),
            actionOnGet: (bullet) => {
                bullet.gameObject.SetActive(true);
                bullet.transform.position = shootPoint.position;
                bullet.transform.rotation = shootPoint.rotation;
                bullet.Init(ReleaseBullet);
            },
            actionOnRelease: (bullet) => bullet.gameObject.SetActive(false),
            actionOnDestroy: (bullet) => Destroy(bullet.gameObject),
            collectionCheck: false,
            defaultCapacity: 20,
            maxSize: 50
        );
    }

    private void Update()
    {
        if (this.gameManager == null || this.gameManager.CurrentState != GameState.Playing)
           return;

        this.timer += Time.deltaTime;
        if (this.timer >= this.fireRate)
        {
            this.Shoot();
            this.timer = 0;
        }
    }

    private void Shoot()
    {
        this.bulletPool.Get();
    }

    private void ReleaseBullet(Bullet bullet)
    {
        this.bulletPool.Release(bullet);
    }
}