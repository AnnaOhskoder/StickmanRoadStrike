using UnityEngine;
using VContainer;

public class RoadGenerator : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject roadPrefab;
    [SerializeField] private float segmentLength = 20f; // Довжина однієї моделі префабу

    private LevelManager levelManager;

    [Inject]
    public void Construct(LevelManager levelManager)
    {
        this.levelManager = levelManager;
    }

    private void Start()
    {
        this.GenerateLevel();
    }

    private void GenerateLevel()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        float targetDistance = this.levelManager.CurrentDistance;

        int segmentsNeeded = Mathf.CeilToInt(targetDistance / this.segmentLength) + 2;

        for (int i = 0; i < segmentsNeeded; i++)
        {
            Vector3 spawnPos = new Vector3(0, 0, i * this.segmentLength);
            GameObject road = Instantiate(this.roadPrefab, spawnPos, Quaternion.identity, transform);
            road.name = $"RoadSegment_{i}";
        }

        Debug.Log($"[RoadGenerator] Generated {segmentsNeeded} segments for {targetDistance}m level.");
    }
}