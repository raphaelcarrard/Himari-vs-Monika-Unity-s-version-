using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Loading : MonoBehaviour
{
    
    void Start()
    {
        StartCoroutine(TimeForLoadTheGame());
    }


    IEnumerator TimeForLoadTheGame()
    {
        yield return new WaitForSeconds(5);
        SceneManager.LoadScene("Menu");
    }
}
