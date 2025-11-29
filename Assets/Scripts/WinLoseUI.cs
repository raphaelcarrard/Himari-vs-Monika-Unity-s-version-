using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLoseUI : MonoBehaviour
{

    public GameObject winDialog;
    public GameObject loseDialog;
    private bool canHide = false;
    void Start()
    {
        winDialog.SetActive(false);
        loseDialog.SetActive(false);
        LevelEnd end = FindFirstObjectByType<LevelEnd>();
        if (end != null)
        {
            end.OnFinish += OnWin;
        }
    }
    
    public void OnWin()
    {
        canHide = false;
        winDialog.SetActive(true);
        PauseMenu.instance.pauseButton.gameObject.SetActive(false);
        PauseMenu.instance.mobileControls.SetActive(false);
        Time.timeScale = 0f;
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        Global.currentLevel = sceneIndex;
        if (sceneIndex == Global.unlockedLevel)
        {
            Global.unlockedLevel++;
            Global.SaveToFile();
        }
        AchievementManager.instance.CheckAchievements();
    }

    public void OnLose()
    {
        canHide = false;
        loseDialog.SetActive(true);
        PauseMenu.instance.pauseButton.gameObject.SetActive(false);
        PauseMenu.instance.mobileControls.SetActive(false);
        Time.timeScale = 0f;
        AdsManager.Instance.interstitialAds.ShowInterstitialAd();
    }

    public void NextLevel()
    {
        canHide = true;
        winDialog.SetActive(false);
        loseDialog.SetActive(false);
        Time.timeScale = 1f;
        int nextLevel = Global.currentLevel + 1;
        if (nextLevel > Global.maxLevels)
        {
            nextLevel = Global.maxLevels;
        }
        Global.currentLevel = nextLevel;
        SceneManager.LoadScene("Level" + nextLevel);
    }

    public void Restart()
    {
        canHide = true;
        winDialog.SetActive(false);
        loseDialog.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void OnMenu()
    {
        canHide = true;
        winDialog.SetActive(false);
        loseDialog.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void OnWinGame()
    {
        canHide = true;
        winDialog.SetActive(false);
        loseDialog.SetActive(false);
        Time.timeScale = 1f;
        SceneManager.LoadScene("WinGame");
    }

    public void OnWinDialogClosed()
    {
        if (canHide)
        {
            Time.timeScale = 1f;
        }
        else
        {
            winDialog.SetActive(true);
        }
    }

    public void OnLoseDialogClosed()
    {
        if (canHide)
        {
            Time.timeScale = 1f;
        }
        else
        {
            loseDialog.SetActive(true);
        }
    }

    public void OnNextLevelButton()
    {
        SoundHandler.PlayClick();
        NextLevel();
    }

    public void OnRestartButton()
    {
        SoundHandler.PlayClick();
        Restart();
    }

    public void OnMenuButton()
    {
        SoundHandler.PlayClick();
        OnMenu();
    }

    public void OnWinGameButton()
    {
        SoundHandler.PlayClick();
        OnWinGame();
    }

}
