using GooglePlayGames;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AchievementManager : MonoBehaviour
{
    
    public static AchievementManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    public void CheckAchievements()
    {
        if(WhereAmI.instance.levelName == "Level1")
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementLevel1, 100f, (bool success) => {});
            Debug.Log("Level 1 Completed");
        }
        if (WhereAmI.instance.levelName == "Level2")
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementLevel2, 100f, (bool success) => { });
            Debug.Log("Level 2 Completed");
        }
        if (WhereAmI.instance.levelName == "Level3")
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementLevel3, 100f, (bool success) => { });
            Debug.Log("Level 3 Completed");
        }
        if (WhereAmI.instance.levelName == "Level4")
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementLevel4, 100f, (bool success) => { });
            Debug.Log("Level 4 Completed");
        }
        if (WhereAmI.instance.levelName == "Level5")
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementLevel5, 100f, (bool success) => { });
            Debug.Log("Level 5 Completed");
        }
        if (WhereAmI.instance.levelName == "Level6")
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementLevel6, 100f, (bool success) => { });
            Debug.Log("Level 6 Completed");
        }
        if (WhereAmI.instance.levelName == "Level7")
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementLevel7, 100f, (bool success) => { });
            Debug.Log("Level 7 Completed");
        }
        if (WhereAmI.instance.levelName == "Level8")
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementLevel8, 100f, (bool success) => { });
            Debug.Log("Level 8 Completed");
        }
        if (WhereAmI.instance.levelName == "Level9")
        {
            PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementLevel9, 100f, (bool success) => { });
            Debug.Log("Level 9 Completed");
        }
        if (WhereAmI.instance.levelName == "WinGame")
        {
            if (Global.goodEnding)
            {
                PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementGoodEnding, 100f, (bool success) => { });
                Debug.Log("Good End achievement unlocked");

            }
            else
            {
                PlayGamesPlatform.Instance.ReportProgress(Achievements.achievementNotGoodEnding, 100f, (bool success) => { });
                Debug.Log("Normal End achievement unlocked");
            }
        }
    }
}
