using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip backgroundMusic;
    public AudioClip clickSound;
    public AudioClip selectSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip drawSound;

    private Dictionary<string, AudioClip> sfxDictionary;
    private bool musicEnabled = true;
    private bool sfxEnabled = true;

    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudio();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeAudio()
    {
        // Create audio sources if not assigned
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        // Initialize SFX dictionary
        sfxDictionary = new Dictionary<string, AudioClip>
        {
            { "click", clickSound },
            { "select", selectSound },
            { "win", winSound },
            { "lose", loseSound },
            { "draw", drawSound }
        };

        // Load saved settings
        LoadSettings();
    }

    void LoadSettings()
    {
        musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
        sfxEnabled = PlayerPrefs.GetInt("SFXEnabled", 1) == 1;

        musicSource.volume = musicEnabled ? 0.5f : 0f;
        sfxSource.volume = sfxEnabled ? 1f : 0f;
    }

    public void PlayMusic()
    {
        if (backgroundMusic != null && musicEnabled && !musicSource.isPlaying)
        {
            musicSource.clip = backgroundMusic;
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void PlaySFX(string soundName)
    {
        if (!sfxEnabled) return;

        if (sfxDictionary.ContainsKey(soundName) && sfxDictionary[soundName] != null)
        {
            sfxSource.PlayOneShot(sfxDictionary[soundName]);
        }
    }

    public void SetMusicEnabled(bool enabled)
    {
        musicEnabled = enabled;
        musicSource.volume = enabled ? 0.5f : 0f;

        if (enabled && !musicSource.isPlaying && backgroundMusic != null)
        {
            PlayMusic();
        }
        else if (!enabled && musicSource.isPlaying)
        {
            StopMusic();
        }
    }

    public void SetSFXEnabled(bool enabled)
    {
        sfxEnabled = enabled;
        sfxSource.volume = enabled ? 1f : 0f;
    }

    public void SetMusicVolume(float volume)
    {
        if (musicEnabled)
        {
            musicSource.volume = Mathf.Clamp01(volume);
        }
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxEnabled)
        {
            sfxSource.volume = Mathf.Clamp01(volume);
        }
    }
}