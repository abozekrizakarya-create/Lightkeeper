using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip bgmClip;
    public AudioClip shootClip;
    public AudioClip pickupClip;
    public AudioClip enemyHitClip;
    public AudioClip hurtClip;
    public AudioClip portalOpenClip;
    public AudioClip clickClip;
    public AudioClip winClip;
    public AudioClip loseClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource != null && bgmClip != null && !musicSource.isPlaying)
        {
            musicSource.clip = bgmClip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayShoot() => PlaySFX(shootClip);
    public void PlayPickup() => PlaySFX(pickupClip);
    public void PlayEnemyHit() => PlaySFX(enemyHitClip);
    public void PlayHurt() => PlaySFX(hurtClip);
    public void PlayPortalOpen() => PlaySFX(portalOpenClip);
    public void PlayClick() => PlaySFX(clickClip);
    public void PlayWin() => PlaySFX(winClip);
    public void PlayLose() => PlaySFX(loseClip);
}
