using UnityEngine;

public class LevelEnd : MonoBehaviour
{

    public System.Action OnFinish;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            OnFinish?.Invoke();
            FindFirstObjectByType<WinLoseUI>().OnWin();
            SoundHandler.PlayWin();
        }
    }
}
