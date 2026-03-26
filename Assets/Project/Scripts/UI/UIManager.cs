using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using VContainer;

public class UIManager : MonoBehaviour
{
    [Header("Main Panels")]
    [SerializeField] private GameObject startPanel;    
    [SerializeField] private GameObject baseGamePanel; 
    [SerializeField] private GameObject winPanel;      
    [SerializeField] private GameObject losePanel;     

    [Header("Health UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage;
    [SerializeField] private Color fullHealthColor = Color.green;
    [SerializeField] private Color lowHealthColor = Color.red;

    [Header("Progress UI")]
    [SerializeField] private Slider distanceSlider;
    [SerializeField] private TextMeshProUGUI distanceText;

    [Header("Economy UI")]
    [SerializeField] private TextMeshProUGUI moneyText;

    [Header("Level UI")]
    [SerializeField] private TextMeshProUGUI levelText;

    // Залежності (Inject)
    private GameManager gameManager;
    private PlayerController playerController;
    private Health playerHealth;
    private WalletManager wallet;
    private LevelManager levelManager;

    [Inject]
    public void Construct(
        GameManager gameManager,
        PlayerController player,
        WalletManager wallet,
        LevelManager levelManager)
    {
        this.gameManager = gameManager;
        this.playerController = player;
        this.wallet = wallet;
        this.levelManager = levelManager;

        if (player != null)
        {
            this.playerHealth = player.GetComponent<Health>();
        }
    }

    private void Start()
    {
        if (this.gameManager == null || this.playerHealth == null || this.wallet == null)
        {
            Debug.LogError("[UIManager] Missing dependencies! Check your LifetimeScope.");
            return;
        }

        this.gameManager.OnGameStarted += this.HandleGameStarted;
        this.gameManager.OnGameWon += this.HandleGameWon;
        this.gameManager.OnGameLost += this.HandleGameLost;

        this.playerHealth.OnHealthChanged += this.UpdateHealthBar;
        this.wallet.OnMoneyChanged += this.UpdateMoneyUI;

        this.SetupInitialState();
    }

    private void Update()
    {
        if (this.gameManager.CurrentState == GameState.Playing && playerController != null)
        {
            this.UpdateProgressUI();
        }
    }

    private void SetupInitialState()
    {
        this.startPanel.SetActive(true);
        this.baseGamePanel.SetActive(false);
        this.winPanel.SetActive(false);
        this.losePanel.SetActive(false);

        this.UpdateHealthBar(this.playerHealth.CurrentHealth, 100);
        this.UpdateMoneyUI(this.wallet.CurrentMoney);

        if (this.levelText != null)
        {
            this.levelText.text =  this.levelManager.CurrentLevel.ToString();
        }
    }

    private void HandleGameStarted()
    {
        this.startPanel.SetActive(false);
        this.baseGamePanel.SetActive(true); // Вмикаємо HUD
    }

    private void HandleGameWon()
    {
        this.baseGamePanel.SetActive(false); // Ховаємо HUD
        this.winPanel.SetActive(true);
    }

    private void HandleGameLost()
    {
        this.baseGamePanel.SetActive(false); // Ховаємо HUD
        this.losePanel.SetActive(true);
    }

    private void UpdateProgressUI()
    {
        if (this.distanceSlider != null)
        {
            this.distanceSlider.value = this.playerController.GetProgress();
        }

        if (this.distanceText != null)
        {
            int distance = Mathf.RoundToInt(this.playerController.transform.position.z);
            this.distanceText.text = $"{distance} m";
        }
    }

    private void UpdateHealthBar(int current, int max)
    {
        float ratio = (float)current / max;
        this.healthSlider.value = ratio;
        this.fillImage.color = Color.Lerp(this.lowHealthColor, this.fullHealthColor, ratio);
    }

    private void UpdateMoneyUI(int totalMoney)
    {
        if (this.moneyText != null)
        {
            moneyText.text = $"$ {totalMoney}";
        }
    }


    public void RetryLevel()
    {
        // Перезавантаження поточної сцени
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        if (this.levelManager != null)
        {
            this.levelManager.NextLevel();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void OnDestroy()
    {
        if (this.gameManager != null)
        {
            this.gameManager.OnGameStarted -= this.HandleGameStarted;
            this.gameManager.OnGameWon -= this.HandleGameWon;
            this.gameManager.OnGameLost -= this.HandleGameLost;
        }

        if (this.playerHealth != null)
        {
            this.playerHealth.OnHealthChanged -= this.UpdateHealthBar;
        }

        if (this.wallet != null)
        {
            this.wallet.OnMoneyChanged -= this.UpdateMoneyUI;

        }
    }
}