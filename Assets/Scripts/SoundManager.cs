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
        audioSource.PlayOneShot(invalidSound);
    }
    public void PlayPop()
    {
        audioSource.PlayOneShot(popSound);
    }
    public void PlayGameOver()
    {
        audioSource.PlayOneShot(gameOverSound);
    }
}