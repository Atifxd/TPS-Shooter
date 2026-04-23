using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SettingsMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject mainPanel;

    [Header("Sliders")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider sensitivitySlider;

    private void Start()
    {
        // Load saved settings
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float savedSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 2f);

        volumeSlider.value = savedVolume;
        sensitivitySlider.value = savedSensitivity;

        // Apply loaded values
        ApplyVolume(savedVolume);
        ApplySensitivity(savedSensitivity);

        // Hook up sliders
        volumeSlider.onValueChanged.AddListener(ApplyVolume);
        sensitivitySlider.onValueChanged.AddListener(ApplySensitivity);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
        mainPanel.SetActive(false);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainPanel.SetActive(true);
        PlayerPrefs.Save();
    }

    private void ApplyVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    private void ApplySensitivity(float value)
    {
        PlayerPrefs.SetFloat("MouseSensitivity", value);
    }
}