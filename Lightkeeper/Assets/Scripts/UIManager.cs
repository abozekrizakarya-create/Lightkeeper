using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    public Text crystalText;
    public Text levelTitleText;
    public Transform heartsContainer;
    public GameObject heartPrefab;
    public Sprite fullHeartSprite;
    public Sprite emptyHeartSprite;

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject losePanel;

    private readonly List<Image> heartImages = new List<Image>();

    private void Awake()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
    }

    public void SetupHearts(int maxHealth)
    {
        if (heartsContainer == null || heartPrefab == null) return;

        foreach (Transform child in heartsContainer)
        {
            Destroy(child.gameObject);
        }
        heartImages.Clear();

        for (int i = 0; i < maxHealth; i++)
        {
            GameObject heartObj = Instantiate(heartPrefab, heartsContainer);
            Image img = heartObj.GetComponent<Image>();
            if (img != null)
            {
                img.sprite = fullHeartSprite;
                heartImages.Add(img);
            }
        }
    }

    public void UpdateHearts(int currentHealth)
    {
        for (int i = 0; i < heartImages.Count; i++)
        {
            heartImages[i].sprite = (i < currentHealth) ? fullHeartSprite : emptyHeartSprite;
        }
    }

    public void UpdateCrystals(int collected, int total)
    {
        if (crystalText == null) return;

        if (total > 0 && collected >= total)
        {
            crystalText.text = $"Crystals: {collected} / {total} (Portal Open!)";
            crystalText.color = new Color(0.45f, 0.95f, 1f, 1f);
        }
        else
        {
            crystalText.text = $"Crystals: {collected} / {total}";
            crystalText.color = Color.white;
        }
    }

    public void SetLevelTitle(string title)
    {
        if (levelTitleText != null)
            levelTitleText.text = title;
    }

    public void ShowPause(bool show)
    {
        if (pausePanel != null)
            pausePanel.SetActive(show);
    }

    public void ShowWin()
    {
        if (winPanel != null)
            winPanel.SetActive(true);
    }

    public void ShowLose()
    {
        if (losePanel != null)
            losePanel.SetActive(true);
    }

    // Button Callbacks
    public void OnPauseButtonClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        if (GameManager.Instance != null)
            GameManager.Instance.TogglePause();
    }

    public void OnResumeClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        if (GameManager.Instance != null)
            GameManager.Instance.TogglePause();
    }

    public void OnRestartClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        if (GameManager.Instance != null)
            GameManager.Instance.RestartLevel();
    }

    public void OnMainMenuClicked()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        if (GameManager.Instance != null)
            GameManager.Instance.LoadMainMenu();
    }
}
