using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{

    private Button[] levelButtons;

    void Start()
    {
        RefreshButtons(true);
    }

    public void RefreshButtons(bool connect = false)
    {
        levelButtons = GetComponentsInChildren<Button>(true);
        for (int i = 0; i < levelButtons.Length; i++)
        {
            int levelIndex = i + 1;
            if (connect)
            {
                levelButtons[i].onClick.RemoveAllListeners();
                levelButtons[i].onClick.AddListener(() => OnLevelButtonClick(levelIndex));
            }
            levelButtons[i].interactable = (levelIndex <= Global.unlockedLevel);
        }
    }

    private void OnLevelButtonClick(int levelToLoad)
    {
        SoundHandler.PlayClick();
        Global.currentLevel = levelToLoad;
        string levelName = "Level" + levelToLoad;
        SceneManager.LoadScene(levelName);
    }
}
