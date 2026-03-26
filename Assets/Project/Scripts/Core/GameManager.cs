using UnityEngine;
using System;
using VContainer;
using VContainer.Unity;
using UnityEngine.InputSystem;

public enum GameState
{
    Ready,
    Playing,
    Won,
    Lost
}

public class GameManager : ITickable
{
    private readonly LevelManager levelManager;
    public event Action OnGameStarted;
    public event Action OnGameWon;
    public event Action OnGameLost;
    

    public GameState CurrentState { get; private set; } = GameState.Ready;

    private readonly PlayerController player;

    private Health playerHealth;

    [Inject]
    public GameManager(LevelManager levelManager)
    {
        this.levelManager = levelManager;
    }

    public void RegisterPlayer(Health playerHealth)
    {
        this.playerHealth = playerHealth;
        this.playerHealth.OnDied += this.LoseGame;
        Debug.Log("Player registered in GameManager");
    }



    public void Tick()
    {
        if (this.CurrentState == GameState.Ready && Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            this.StartGame();
        }
    }

    private void StartGame()
    {
        this.CurrentState = GameState.Playing;
        this.OnGameStarted?.Invoke();
        Debug.Log("Game Started!");
    }

    public void WinGame()
    {
        if (this.CurrentState != GameState.Playing) return;

        this.CurrentState = GameState.Won;
        this.OnGameWon?.Invoke();
    }

    private void LoseGame()
    {
        if (CurrentState != GameState.Playing) return;

        this.CurrentState = GameState.Lost;
        this.OnGameLost?.Invoke();
        Debug.Log("You Lose!");
    }

    private void RestartLevel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
    }


}