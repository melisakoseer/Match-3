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
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(swapSound, 0.1f);
    }

    public void PlayInvalid()
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(invalidSound);
    }

    public void PlayGameOver()
    {
        audioSource.pitch = 1f;
        audioSource.PlayOneShot(gameOverSound);
    }

    // Pitch rises with each combo step: 1.0, 1.1, 1.2 ... up to 1.5
    public void PlayPop(int combo)
    {
        audioSource.pitch = Mathf.Min(1f + (combo - 1) * 0.1f, 1.5f);
        audioSource.PlayOneShot(popSound);
    }
}
