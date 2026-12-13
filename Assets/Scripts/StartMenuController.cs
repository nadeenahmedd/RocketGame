using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;

/// <summary>
/// Start menu controller for a Unity game (uGUI).
/// Attach to an empty GameObject (e.g. "MenuManager") in your MainMenu scene
/// and hook the references up in the Inspector.
/// </summary>
public class StartMenuController : MonoBehaviour
{
    [Header("Scene")]
    [Tooltip("Exact name of your game scene (must be in File > Build Settings).")]
    [SerializeField] private string gameSceneName = "GameScene";

    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Settings UI (optional)")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private AudioMixer audioMixer;       // expose a param named "MasterVolume"
    [SerializeField] private string volumeParameter = "MasterVolume";

    private const string VolumeKey = "MasterVolume";

    private void Start()
    {
        // Make sure time is running if we came back from a paused game.
        Time.timeScale = 1f;

        ShowMain();

        // Load saved settings
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(savedVolume);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
        ApplyVolume(savedVolume);

        if (fullscreenToggle != null)
        {
            fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
            fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
        }
    }

    // ---------- Button callbacks (hook these to Button OnClick) ----------

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        PlayerPrefs.Save();
        ShowMain();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- Settings ----------

    public void SetVolume(float value)
    {
        PlayerPrefs.SetFloat(VolumeKey, value);
        ApplyVolume(value);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    private void ApplyVolume(float value)
    {
        if (audioMixer != null)
        {
            // Slider 0..1 -> decibels (-80..0)
            float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
            audioMixer.SetFloat(volumeParameter, dB);
        }
        else
        {
            AudioListener.volume = value;
        }
    }

    private void ShowMain()
    {
        mainPanel.SetActive(true);
        settingsPanel.SetActive(false);
    }
}
