using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("-----Audio Sources-----")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;   // new

    [Header("-----Audio Clips-----")]
    public AudioClip background;
    public AudioClip chestCollectSFX;   // new

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    public void PlayChestSound()
    {
        if (chestCollectSFX != null)
        {
            sfxSource.PlayOneShot(chestCollectSFX);
        }
    }
}
