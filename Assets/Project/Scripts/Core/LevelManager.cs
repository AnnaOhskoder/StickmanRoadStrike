using UnityEngine;
using System;

public class LevelManager
{
    public event Action<int> OnLevelChanged;

    public int CurrentLevel { get; private set; }
    public float CurrentDistance { get; private set; }
    public int CurrentEnemyCount { get; private set; }

    private readonly float baseDistance = 100;      
    private readonly float distanceMultiplier = 1.1f; 
    private readonly int baseEnemies = 15;            
    private readonly int enemiesPerLevel = 4;        

    public LevelManager()
    {
        this.CurrentLevel = PlayerPrefs.GetInt("SavedLevel", 1);

        this.CalculateLevelParams();
    }

    public void NextLevel()
    {
        this.CurrentLevel++;

        PlayerPrefs.SetInt("SavedLevel", this.CurrentLevel);
        PlayerPrefs.Save();

        this.CalculateLevelParams();

        this.OnLevelChanged?.Invoke(this.CurrentLevel);

        Debug.Log($"<color=green>Level Advanced!</color> Now Level: {this.CurrentLevel}. Target: {this.CurrentDistance}m");
    }

    private void CalculateLevelParams()
    {
        // Формула експоненціального росту дистанції
        this.CurrentDistance = this.baseDistance * Mathf.Pow(this.distanceMultiplier, this.CurrentLevel - 1);

        // Формула лінійного росту кількості ворогів
        this.CurrentEnemyCount = this.baseEnemies + (this.CurrentLevel - 1) * this.enemiesPerLevel;
    }

  
}