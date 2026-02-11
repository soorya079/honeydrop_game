using UnityEngine;

public class SettingsButtonController : MonoBehaviour
{
    public GameObject musicOnButton;
    public GameObject musicOffButton;
    public GameObject sfxOnButton;
    public GameObject sfxOffButton;

    void Start()
    {
        UpdateButtonStates();
    }

    public void OnMusicOn()
    {
        AudioManager.instance.MusicOn();
        UpdateButtonStates();
    }

    public void OnMusicOff()
    {
        AudioManager.instance.MusicOff();
        UpdateButtonStates();
    }

    public void OnSFXOn()
    {
        AudioManager.instance.SFXOn();
        UpdateButtonStates();
    }

    public void OnSFXOff()
    {
        AudioManager.instance.SFXOff();
        UpdateButtonStates();
    }

    void UpdateButtonStates()
    {
        bool isMusicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        bool isSFXOn = PlayerPrefs.GetInt("SFXOn", 1) == 1;

        musicOnButton.SetActive(!isMusicOn);
        musicOffButton.SetActive(isMusicOn);
        sfxOnButton.SetActive(!isSFXOn);
        sfxOffButton.SetActive(isSFXOn);
    }
}
