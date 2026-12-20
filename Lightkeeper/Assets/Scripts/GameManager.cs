using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Level Progress")]
    public int totalCrystals;
    public int collectedCrystals;

    private ExitPortal exitPortal;
    private UIManager uiManager;
    private bool levelEnded = false;
    private bool isPaused = false;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        totalCrystals = FindObjectsOfType<CrystalCollectible>().Length;
        collectedCrystals = 0;
        exitPortal = FindObjectOfType<ExitPortal>();
        uiManager = FindObjectOfType<UIManager>();

        if (exitPortal != null)
        {
            exitPortal.LockPortal();
        }

        if (uiManager != null)
        {
            string sceneName = SceneManager.GetActiveScene().name;
            uiManager.SetLevelTitle(sceneName == "Level2" ? "Level 2: Deep Cavern" : "Level 1: Cave Entrance");
            uiManager.UpdateCrystals(collectedCrystals, totalCrystals);

            PlayerHealth ph = FindObjectOfType<PlayerHealth>();
            if (ph != null)
            {
                uiManager.SetupHearts(ph.maxHealth);
                uiManager.UpdateHearts(ph.CurrentHealth);
            }
        }
    }

    private void Update()
    {
        if (!levelEnded && Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void CollectCrystal()
    {
        if (levelEnded) return;

        collectedCrystals++;

        if (uiManager != null)
            uiManager.UpdateCrystals(collectedCrystals, totalCrystals);

        if (collectedCrystals >= totalCrystals && exitPortal != null)
        {
            exitPortal.UnlockPortal();
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayPortalOpen();
        }
    }

    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        if (uiManager != null)
            uiManager.UpdateHearts(currentHealth);
    }

    public void TogglePause()
    {
        if (levelEnded) return;

        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (uiManager != null)
            uiManager.ShowPause(isPaused);
    }

    public void CompleteLevel()
    {
        if (levelEnded) return;
        levelEnded = true;

        string currentScene = SceneManager.GetActiveScene().name;
        if (currentScene == "Level1" && Application.CanStreamedLevelBeLoaded("Level2"))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("Level2");
        }
        else
        {
            Time.timeScale = 0f;
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayWin();
            if (uiManager != null)
                uiManager.ShowWin();
        }
    }

    public void LoseGame()
    {
        if (levelEnded) return;
        levelEnded = true;
        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayLose();
        if (uiManager != null)
            uiManager.ShowLose();
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
