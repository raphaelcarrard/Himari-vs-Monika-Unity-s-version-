using UnityEngine;

public class SoundHandler : MonoBehaviour
{
    [Header("Audio Clips")]
    public AudioClip dropSound;
    public AudioClip clickSound;
    public AudioClip shootSound;
    public AudioClip enemyHitSound;
    public AudioClip playerHitSound;
    public AudioClip walkSound;
    public AudioClip jumpSound;
    public AudioClip landSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip greenLiquidSound;

    [Header("Audio Sources")]
    public AudioSource musicPlayer;
    public AudioSource dropPlayer;
    public AudioSource clickPlayer;
    public AudioSource shootPlayer;
    public AudioSource enemyHitPlayer;
    public AudioSource playerHitPlayer;
    public AudioSource groundPlayer;
    public AudioSource leaveGroundPlayer;
    public AudioSource endPlayer;

    [Header("Settings")]
    public float walkRate = 400000f;
    private float prevWalk = -1f;
    private float musicMin = -40f;
    private float sfxMin = -40f;
    private float sfxLevel = 0f;

    private static SoundHandler instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public static void UpdateVolume()
    {
        if (instance != null)
        {
            instance.ApplyVolume();
        }
    }

    private void ApplyVolume()
    {
        if (Global.musicLevel > 0)
        {
            float db = MapRange(Global.musicLevel, 0, 100, musicMin, 0);
            musicPlayer.volume = DBToLinear(db);
            if (!musicPlayer.isPlaying)
            {
                musicPlayer.Play();
            }
        }
        else
        {
            musicPlayer.Stop();
        }
        sfxLevel = MapRange(Global.sfxLevel, 0, 100, sfxMin, 0);
    }

    private float MapRange(float v, float inA, float inB, float outA, float outB)
    {
        return (v - inA) / (inB - inA) * (outB - outA) + outA;
    }

    private float DBToLinear(float db)
    {
        return Mathf.Pow(10f, db / 20f);
    }

    private void Play(AudioSource player, AudioClip clip, bool pitchRandom = true)
    {
        if (clip == null || player == null)
        {
            return;
        }
        if (sfxLevel > sfxMin)
        {
            player.Stop();
            player.clip = clip;
            player.volume = DBToLinear(sfxLevel);
            if (pitchRandom)
            {
                player.pitch = Random.Range(0.9f, 1.1f);
            }
            else
            {
                player.pitch = 1f;
            }
            player.Play();
        }
    }

    public static void PlayDrop() => instance.Play(instance.dropPlayer, instance.dropSound);
    public static void PlayClick() => instance.Play(instance.clickPlayer, instance.clickSound);
    public static void PlayShoot() => instance.Play(instance.shootPlayer, instance.shootSound);
    public static void PlayEnemyHit() => instance.Play(instance.enemyHitPlayer, instance.enemyHitSound);
    public static void PlayPlayerHit() => instance.Play(instance.playerHitPlayer, instance.playerHitSound);
    public static void PlayJump() => instance.Play(instance.leaveGroundPlayer, instance.jumpSound);
    public static void PlayLand() => instance.Play(instance.leaveGroundPlayer, instance.landSound);
    public static void PlayWin() => instance.Play(instance.endPlayer, instance.winSound, false);
    public static void PlayLose() => instance.Play(instance.endPlayer, instance.loseSound, false);
    public static void PlayGreenLiquidLose() => instance.Play(instance.endPlayer, instance.greenLiquidSound, false);

    public static void PlayWalk()
    {
        float now = Time.realtimeSinceStartup * 1_000_000f;
        if (now > instance.prevWalk + instance.walkRate)
        {
            instance.prevWalk = now;
            instance.Play(instance.groundPlayer, instance.walkSound, true);
        }
    }
}
