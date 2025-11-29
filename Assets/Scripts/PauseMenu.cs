using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{

    public static PauseMenu instance;

    public GameObject popupDialog;
    public GameObject mobileControls;
    public Button pauseButton;
    public Button resumeButton;
    public Button restartButton;
    public Button menuButton;
    private bool isPaused = false;

    void Awake()
    {
        instance = this;    
    }
    void Start()
    {
        pauseButton.Select();
        pauseButton.onClick.AddListener(OnPauseButtonPressed);
        resumeButton.onClick.AddListener(OnResumeButtonPressed);
        restartButton.onClick.AddListener(OnRestartButtonPressed);
        menuButton.onClick.AddListener(OnMenuButtonPressed);
        popupDialog.SetActive(false);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    private void PauseGame()
    {
        pauseButton.gameObject.SetActive(false);
        mobileControls.SetActive(false);
        isPaused = true;
        Time.timeScale = 0f;
        popupDialog.SetActive(true);
    }

    private void ResumeGame()
    {
        pauseButton.gameObject.SetActive(true);
        mobileControls.SetActive(true);
        isPaused = false;
        Time.timeScale = 1f;
        popupDialog.SetActive(false);
    }

    private void OnPauseButtonPressed()
    {
        PauseGame();
    }

    private void OnResumeButtonPressed()
    {
        ResumeGame();
    }

    private void OnRestartButtonPressed()
    {
        SoundHandler.PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnMenuButtonPressed()
    {
        SoundHandler.PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
