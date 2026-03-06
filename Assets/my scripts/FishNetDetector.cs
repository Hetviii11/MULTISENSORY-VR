using UnityEngine;
using System.Collections.Generic;

public class FishNetDetector : MonoBehaviour
{
    public GameObject fishNetOnDeck;

    public AudioClip netOnDeckSplash, fishesFlopping;

    public List<GameObject> capturedItemsAnimator;
    
    AudioSource audioSource;

    public void Awake()
    {
        PrepareAudioSource();
    }

    public void PrepareAudioSource()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FishNet"))
        {
            foreach (Transform child in other.transform)
            {
                child.gameObject.SetActive(false);
            }

            fishNetOnDeck.SetActive(true);
            PlayNetOnDeckSplash();
            Invoke("PlayFishesFlopping", .1f);
        }
    }

    public void PlayNetOnDeckSplash()
    {
        audioSource.PlayOneShot(netOnDeckSplash);
    }
    public void PlayFishesFlopping()
    {
        audioSource.PlayOneShot(fishesFlopping);
        foreach(var cia in capturedItemsAnimator)
        {
            cia.gameObject.SetActive(true);
        }
    }
}
