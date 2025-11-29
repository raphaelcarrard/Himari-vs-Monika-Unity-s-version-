using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class EndScreen : MonoBehaviour
{

    [Header("UI References")]
    public Button menuButton;
    public TextMeshProUGUI endingLabel;
    public GameObject textureWin;
    public GameObject textureLose;

    void Start()
    {
        if (menuButton != null)
        {
            menuButton.Select();
        }
        if (Global.goodEnding)
        {
            endingLabel.text = "You pressed the delete button on Monika and saved everyone";
            textureWin.SetActive(true);
            textureLose.SetActive(false);
            AchievementManager.instance.CheckAchievements();
        }
        else
        {
            endingLabel.text = "But you don't pressed the delete button... so Just Monika!";
            textureWin.SetActive(false);
            textureLose.SetActive(true);
            AchievementManager.instance.CheckAchievements();
        }
        menuButton.onClick.AddListener(OnMenuButtonPressed);
    }

    private void OnMenuButtonPressed()
    {
        SoundHandler.PlayClick();
        Global.goodEnding = false;
        SceneManager.LoadScene("Menu");
    }
}
