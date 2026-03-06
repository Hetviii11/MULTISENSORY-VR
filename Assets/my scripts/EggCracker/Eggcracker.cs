using UnityEngine;

public class EggBreaker : MonoBehaviour
{
    // Public GameObject references
    public GameObject fullegg;
    public GameObject crack1egg;
    public GameObject crack2egg2;
    public GameObject fullbrokenegg2;
    public GameObject locomotor;
    public GameObject crack4eggfbx;
    public GameObject crack5eggfbx;

    // New public field for the audio clip
    public AudioClip eggcracking;
    private AudioSource audioSource;
    
    private int hitCount = 0;

    private void Start()
    {
        // Get the AudioSource component attached to this GameObject.
        // If one doesn't exist, this code will automatically add it.
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Assign the public crackSound AudioClip to the AudioSource
        // so it knows which sound to play.
        if (eggcracking != null)
        {
            audioSource.clip = eggcracking;
        }

        // Ensure the egg always starts in the correct state
        fullegg.SetActive(true);
        crack1egg.SetActive(false);
        crack2egg2.SetActive(false);
        fullbrokenegg2.SetActive(false);
        crack4eggfbx.SetActive(false);
        crack5eggfbx.SetActive(false);
        locomotor.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        // This if statement ensures the sound only plays if the object hitting
        // the egg has the "Hand" tag.
        if (other.CompareTag("Hand")) 
        {
            // Only play the sound if the egg is not yet fully broken.
            // There are 5 hit stages, so the sound should only play for hits 1-4.
            if (hitCount < 5)
            {
                if (audioSource != null && eggcracking != null)
                {
                    // Plays the assigned AudioClip one time.
                    audioSource.Play();
                }
            }

            // Increment hit count and change egg state
            hitCount++;

            if (hitCount == 1)
            {
                fullegg.SetActive(true);
                crack1egg.SetActive(true);
            }
            else if (hitCount == 2)
            {
                fullegg.SetActive(false);
                crack1egg.SetActive(false);
                crack2egg2.SetActive(true);
            }
            else if (hitCount == 3)
            {
                crack2egg2.SetActive(false);
                fullbrokenegg2.SetActive(true);
            }
            else if (hitCount == 4)
            {
                fullbrokenegg2.SetActive(false);
                crack4eggfbx.SetActive(true);
            }
            else if (hitCount == 5)
            {
                crack4eggfbx.SetActive(false);
                crack5eggfbx.SetActive(true);
                locomotor.SetActive(true);
            }
        }
    }
}