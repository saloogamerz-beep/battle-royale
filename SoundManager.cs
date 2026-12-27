
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource musicSource;
    public AudioSource effectsSource;

    public AudioClip backgroundMusic;
    public AudioClip gunSound;
    public AudioClip footstepSound;
    public AudioClip explosionSound;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlayGunSound()
    {
        PlayEffect(gunSound);
    }

    public void PlayFootstepSound()
    {
        PlayEffect(footstepSound);
    }

    public void PlayExplosionSound()
    {
        PlayEffect(explosionSound);
    }

    void PlayEffect(AudioClip clip)
    {
        if (effectsSource != null && clip != null)
        {
            effectsSource.PlayOneShot(clip);
        }
    }

    public void SetMusicVolume(float volume)
    {
        if (musicSource != null)
            musicSource.volume = volume;
    }

    public void SetEffectsVolume(float volume)
    {
        if (effectsSource != null)
            effectsSource.volume = volume;
    }
}
