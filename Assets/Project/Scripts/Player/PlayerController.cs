using UnityEngine;
using VContainer;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5.0f;
    private float finishLineZ = 200f;

    private GameManager gameManager;
    private float startZ;
    private LevelManager levelManager;

    [Inject]
    public void Construct(GameManager gameManager, LevelManager levelManager)
    {
        this.gameManager = gameManager;
        this.levelManager = levelManager;

        this.finishLineZ = this.levelManager.CurrentDistance;

        Debug.Log($"Player initialized for Level {this.levelManager.CurrentLevel}. Target: {this.finishLineZ}m");

        if (TryGetComponent(out Health health))
        {
            this.gameManager.RegisterPlayer(health);
        }
    }

    private void Awake()
    {
       this.startZ = this.transform.position.z;
    }

  
    public float GetProgress()
    {
        float currentDist = this.transform.position.z - this.startZ;
        float totalDist = this.finishLineZ - this.startZ;
        return Mathf.Clamp01(currentDist / totalDist);
    }

    private void Update()
    {
        if (this.gameManager.CurrentState != GameState.Playing) return;

        this.transform.Translate(Vector3.forward * this.speed * Time.deltaTime);

        if (this.transform.position.z >= this.finishLineZ)
        {
            this.gameManager.WinGame();
        }
    }
}