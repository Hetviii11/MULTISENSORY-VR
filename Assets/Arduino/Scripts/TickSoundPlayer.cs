using UnityEngine;

public class TickSoundPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    public void PlayTick()
    {
        // If already playing, skip
        if (audioSource.isPlaying)
            return;

        audioSource.Play();
    }
}
