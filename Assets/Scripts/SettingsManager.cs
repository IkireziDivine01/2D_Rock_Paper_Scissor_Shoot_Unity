using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Toggle References")]
    public Toggle musicToggle;
    public Toggle sfxToggle;

    [Header("Background Color")]
    public Image backgroundImage;
    public Button[] colorButtons;
    public Color[] colorOptions;

    private const string MUSIC_KEY = "MusicEnabled";
    private const string SFX_KEY = "SFXEnabled";
    private const string BG_COLOR_KEY = "BackgroundColor";

    void Start()
    {
        LoadSettings();
        SetupListeners();
    }

    void SetupListeners()
    {
        musicToggle.onValueChanged.AddListener(OnMusicToggleChanged);
        sfxToggle.onValueChanged.AddListener(OnSFXToggleChanged);

        // Setup color buttons
        for (int i = 0; i < colorButtons.Length; i++)
        {
            int index = i; // Capture for closure
            colorButtons[i].onClick.AddListener(() => OnColorButtonClicked(index));
        }
    }

    void LoadSettings()
    {
        // Load music setting (default: true)
        bool musicEnabled = PlayerPrefs.GetInt(MUSIC_KEY, 1) == 1;
        musicToggle.isOn = musicEnabled;
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicEnabled(musicEnabled);
        }

        // Load SFX setting (default: true)
        bool sfxEnabled = PlayerPrefs.GetInt(SFX_KEY, 1) == 1;
        sfxToggle.isOn = sfxEnabled;
        
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXEnabled(sfxEnabled);
        }

        // Load background color
        int colorIndex = PlayerPrefs.GetInt(BG_COLOR_KEY, 0);
        if (backgroundImage != null && colorOptions.Length > 0)
        {
            backgroundImage.color = colorOptions[Mathf.Clamp(colorIndex, 0, colorOptions.Length - 1)];
        }
    }

    void OnMusicToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt(MUSIC_KEY, isOn ? 1 : 0);
        PlayerPrefs.Save();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicEnabled(isOn);
        }
    }

    void OnSFXToggleChanged(bool isOn)
    {
        PlayerPrefs.SetInt(SFX_KEY, isOn ? 1 : 0);
        PlayerPrefs.Save();

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXEnabled(isOn);
        }
    }

    void OnColorButtonClicked(int colorIndex)
    {
        if (colorIndex < 0 || colorIndex >= colorOptions.Length) return;

        PlayerPrefs.SetInt(BG_COLOR_KEY, colorIndex);
        PlayerPrefs.Save();

        if (backgroundImage != null)
        {
            backgroundImage.color = colorOptions[colorIndex];
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX("click");
        }
    }

    // Static method to apply settings in any scene
    public static void ApplySettingsToScene(Image backgroundImage)
    {
        if (backgroundImage == null) return;

        int colorIndex = PlayerPrefs.GetInt(BG_COLOR_KEY, 0);
        SettingsManager settingsManager = FindFirstObjectByType<SettingsManager>();
        
        if (settingsManager != null && settingsManager.colorOptions.Length > 0)
        {
            backgroundImage.color = settingsManager.colorOptions[Mathf.Clamp(colorIndex, 0, settingsManager.colorOptions.Length - 1)];
        }
    }
}