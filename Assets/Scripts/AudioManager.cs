using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            ApplySavedSettings();
            PlayMusicIfEnabled();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void ApplySavedSettings()
    {
        bool isMusicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        bool isSFXOn = PlayerPrefs.GetInt("SFXOn", 1) == 1;

        musicSource.mute = !isMusicOn;
        sfxSource.mute = !isSFXOn;
    }

    void PlayMusicIfEnabled()
    {
        if (!musicSource.isPlaying && !musicSource.mute && musicSource.clip != null)
        {
            musicSource.Play();
        }
    }

    public void MusicOn()
    {
        PlayerPrefs.SetInt("MusicOn", 1);
        musicSource.mute = false;
        if (!musicSource.isPlaying)
            musicSource.Play();
    }

    public void MusicOff()
    {
        PlayerPrefs.SetInt("MusicOn", 0);
        musicSource.mute = true;
    }

    public void SFXOn()
    {
        PlayerPrefs.SetInt("SFXOn", 1);
        sfxSource.mute = false;
    }

    public void SFXOff()
    {
        PlayerPrefs.SetInt("SFXOn", 0);
        sfxSource.mute = true;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (PlayerPrefs.GetInt("SFXOn", 1) == 1 && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
