using System.IO;
using UnityEngine;

public static class Global
{

    private static string saveFile = Path.Combine(Application.persistentDataPath, "save.json");

    public static int currentLevel = 1;
    public static int unlockedLevel = 1;
    public static int maxLevels = 9;
    public static int powerCount;
    public static float musicLevel;
    public static float sfxLevel;
    public static bool showFPS;
    public static bool hasWon;
    public static bool goodEnding;

    private static bool initialized = false;

    [System.Serializable]
    private class SaveData
    {
        public int unlockedLevel;
        public int powerCount;
        public float musicLevel;
        public float sfxLevel;
        public bool showFPS;
        public bool hasWon;
    }

    private static void Initialize()
    {
        if (initialized)
        {
            return;
        }
        initialized = true;
        LoadFromFile();
        #if !UNITY_WEBGL && !UNITY_ANDROID && !UNITY_IOS
        Screen.fullScreen = true;
        #endif
    }

    static Global()
    {
        Initialize();
    }

    public static void SaveToFile()
    {
        if (musicLevel <= 0)
        {
            musicLevel = 0.1f;
        }
        if (sfxLevel <= 0)
        {
            sfxLevel = 0.1f;
        }
        unlockedLevel = Mathf.Clamp(unlockedLevel, 1, maxLevels);
        SaveData data = new SaveData()
        {
            unlockedLevel = unlockedLevel,
            powerCount = powerCount,
            musicLevel = musicLevel,
            sfxLevel = sfxLevel,
            showFPS = showFPS,
            hasWon = hasWon
        };
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(saveFile, json);
        SoundHandler.UpdateVolume();
    }

    public static void LoadFromFile()
    {
        if (File.Exists(saveFile))
        {
            string json = File.ReadAllText(saveFile);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            unlockedLevel = data.unlockedLevel;
            powerCount = data.powerCount;
            musicLevel = data.musicLevel;
            sfxLevel = data.sfxLevel;
            showFPS = data.showFPS;
            hasWon = data.hasWon;
        }
        else
        {
            unlockedLevel = 1;
            powerCount = 0;
            musicLevel = 80;
            sfxLevel = 100;
            showFPS = false;
            hasWon = false;
            SaveToFile();
        }
        SoundHandler.UpdateVolume();
    }

    public static void Update()
    {
        if (Input.GetKeyDown(KeyCode.F11))
        {
            Screen.fullScreen = !Screen.fullScreen;
        }
    }
}
