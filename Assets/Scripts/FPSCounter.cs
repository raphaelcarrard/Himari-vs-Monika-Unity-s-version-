using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{

    public TextMeshProUGUI fpsLabel;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (Global.showFPS)
        {
            fpsLabel.gameObject.SetActive(true);
            fpsLabel.text = "FPS: " + Mathf.RoundToInt(1f / Time.unscaledDeltaTime).ToString();
        }
        else
        {
            fpsLabel.gameObject.SetActive(false);
        }
    }
}
