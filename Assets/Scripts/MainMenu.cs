using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    [Header("UI Elements")]
    public Slider musicSlider;
    public Slider sfxSlider;
    public Toggle fpsToggle;

    public GameObject settingsPanel;
    public GameObject levelSelectPanel;
    public GameObject levelContainer;
    public Button playButton;
    public Button quitButton;

    void Start()
    {
        musicSlider.value = Global.musicLevel;
        sfxSlider.value = Global.sfxLevel;
        fpsToggle.isOn = Global.showFPS;
        playButton.Select();
    }

    public void OnPlayPressed()
    {
        SoundHandler.PlayClick();
        string sceneName = "Level" + Global.unlockedLevel;
        SceneManager.LoadScene(sceneName);
    }

    public void OnSettingsPressed()
    {
        SoundHandler.PlayClick();
        settingsPanel.SetActive(true);
    }

    public void OnLevelSelectPressed()
    {
        SoundHandler.PlayClick();
        Global.LoadFromFile();
        levelContainer.GetComponent<LevelSelect>().RefreshButtons();
        levelSelectPanel.SetActive(true);
    }

    public void OnQuitPressed()
    {
        SoundHandler.PlayClick();
        Application.Quit();
    }

    public void OnBackPressed()
    {
        SoundHandler.PlayClick();
        levelSelectPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }

    public void OnMusicValueChanged(float value)
    {
        Global.musicLevel = (int)value;
        Global.SaveToFile();
        SoundHandler.UpdateVolume();
    }

    public void OnSFXValueChanged(float value)
    {
        Global.sfxLevel = (int)value;
        Global.SaveToFile();
        SoundHandler.UpdateVolume();
    }

    public void OnFPSToggle(bool value)
    {
        SoundHandler.PlayClick();
        Global.showFPS = value;
        Global.SaveToFile();
    }
}
