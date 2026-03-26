using UnityEngine;
using VContainer;
using VContainer.Unity;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnDelay = 0.1f; // Затримка між появою ворогів
    [SerializeField] private float spawnDistanceOffset = 5f; // Відступ перед машиною (5м)
    [SerializeField] private float roadWidth = 5f; // Ширина розкиду (5м)

    private IObjectResolver container;
    private LevelManager levelManager;
    private GameManager gameManager;
    private PlayerController player;

    [Inject]
    public void Construct(
        IObjectResolver container,
        LevelManager levelManager,
        GameManager gameManager,
        PlayerController player)
    {
        this.container = container;
        this.levelManager = levelManager;
        this.gameManager = gameManager;
        this.player = player;
    }

    private void Start()
    {
        this.gameManager.OnGameStarted += this.StartSpawning;
    }

    private void OnDestroy()
    {
        if (this.gameManager != null)
        {
            this.gameManager.OnGameStarted -= this.StartSpawning;
        }
    }

    private void StartSpawning()
    {
        StartCoroutine(this.SpawnEnemiesRoutine());
    }

    private IEnumerator SpawnEnemiesRoutine()
    {
        int count = this.levelManager.CurrentEnemyCount;
        float startZ = this.player.transform.position.z + this.spawnDistanceOffset;
        float endZ = this.levelManager.CurrentDistance;

        for (int i = 0; i < count; i++)
        {
            Vector3 spawnPos = this.GetRandomPosition(startZ, endZ);

            this.container.Instantiate(this.enemyPrefab, spawnPos, Quaternion.Euler(0, 180, 0), this.transform);

            yield return new WaitForSeconds(this.spawnDelay);
        }
    }

    private Vector3 GetRandomPosition(float minZ, float maxZ)
    {
        float halfWidth = this.roadWidth / 2f;
        float x = Random.Range(-halfWidth, halfWidth);

        float z = Random.Range(minZ, maxZ);

        return new Vector3(x, 0f, z);
    }
}