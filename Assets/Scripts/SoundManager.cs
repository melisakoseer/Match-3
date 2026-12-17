using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public AudioClip swapSound;
    public AudioClip invalidSound;
    public AudioClip popSound;
    public AudioClip gameOverSound;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySwap()
    {
        audioSource.PlayOneShot(swapSound, 0.1f);
    }
    public void PlayInvalid()
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(invalidSound);
    }
    public void PlayPop()
    {
        audioSource.PlayOneShot(popSound);
    }
    public void PlayGameOver()
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(gameOverSound);
    }
    public void PlayPop(int combo)
    {
        audioSource.pitch = Mathf.Min(1f + (combo - 1) * 0.1f, 1.5f);   // en fazla 1.5 // combo 1 - 1.0, combo 2 - 1.1, ...
        audioSource.PlayOneShot(popSound);
    }
}