using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Menu Pages")]
    public GameObject homePage;
    public GameObject howToPlayPage;
    public GameObject aboutPage;
    public GameObject settingsPage;

    [Header("Home Page Buttons")]
    public Button startGameButton;
    public Button exitButton;
    public Button howToPlayButton;
    public Button aboutButton;
    public Button settingsButton;

    [Header("Back Buttons")]
    public Button howToPlayBackButton;
    public Button aboutBackButton;
    public Button settingsBackButton;

    void Start()
    {
        // Setup button listeners
        startGameButton.onClick.AddListener(StartGame);
        exitButton.onClick.AddListener(ExitGame);
        howToPlayButton.onClick.AddListener(() => ShowPage("HowToPlay"));
        aboutButton.onClick.AddListener(() => ShowPage("About"));
        settingsButton.onClick.AddListener(() => ShowPage("Settings"));

        howToPlayBackButton.onClick.AddListener(() => ShowPage("Home"));
        aboutBackButton.onClick.AddListener(() => ShowPage("Home"));
        settingsBackButton.onClick.AddListener(() => ShowPage("Home"));

        // Show home page by default
        ShowPage("Home");

        // Start background music
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic();
        }
    }

    void ShowPage(string pageName)
    {
        // Hide all pages
        homePage.SetActive(false);
        howToPlayPage.SetActive(false);
        aboutPage.SetActive(false);
        settingsPage.SetActive(false);

        // Show requested page
        switch (pageName)
        {
            case "Home":
                homePage.SetActive(true);
                break;
            case "HowToPlay":
                howToPlayPage.SetActive(true);
                break;
            case "About":
                aboutPage.SetActive(true);
                break;
            case "Settings":
                settingsPage.SetActive(true);
                break;
        }

        // Play navigation sound
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("click");
        }
    }

    void StartGame()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("click");
        }
        SceneManager.LoadScene("GameScene");
    }

    void ExitGame()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("click");
        }
        
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}