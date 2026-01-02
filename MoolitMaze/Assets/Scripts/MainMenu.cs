using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Menu Groups")]
    public GameObject mainMenuButtons;   // <--- NEW: The group with Play/Settings/Quit
    public GameObject settingsPanel;
    public GameObject levelButtonsGroup;

    [Header("Settings Controls")]
    public Slider sensitivitySlider;

    void Start()
    {
        // 1. Reset everything to correct state
        if (mainMenuButtons != null) mainMenuButtons.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (levelButtonsGroup != null) levelButtonsGroup.SetActive(false);

        // 2. Load Sensitivity
        float savedSens = PlayerPrefs.GetFloat("MouseSens", 200f);
        if (sensitivitySlider != null)
        {
            sensitivitySlider.value = savedSens;
            sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
        }
    }

    // --- PLAY BUTTON ---
    public void ToggleLevelButtons()
    {
        bool isActive = levelButtonsGroup.activeSelf;
        levelButtonsGroup.SetActive(!isActive);
    }

    // --- LEVEL BUTTONS ---
    public void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // --- SETTINGS LOGIC (Updated) ---
    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
        mainMenuButtons.SetActive(false); // <--- Hides the main buttons
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        mainMenuButtons.SetActive(true); // <--- Shows them again
    }

    // --- SENSITIVITY ---
    public void SetSensitivity(float value)
    {
        PlayerPrefs.SetFloat("MouseSens", value);
        PlayerPrefs.Save();
    }

    // --- QUIT ---
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }
}