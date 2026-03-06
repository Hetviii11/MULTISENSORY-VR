using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Required for Coroutines

public class SceneLoaderOnTrigger : MonoBehaviour
{
    [Tooltip("Name of the scene to load when the XR Origin passes through this trigger.")]
    public string sceneToLoad;

    [Tooltip("Tag of the GameObject that should trigger the scene load, e.g. XR Origin, Player, etc.")]
    public string triggerTag = "Player";

    [Tooltip("Delay in seconds before the scene loads, allowing for a visual fade.")]
    public float loadDelay = 2.0f; 

    private bool hasTriggered = false;

    private void Reset()
    {
        sceneToLoad = "turtle on the boat scene";
        triggerTag = "Player";
        loadDelay = 2.0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        // 1. Check if the entering object is the target AND prevent re-triggering
        if (other.CompareTag(triggerTag) && !hasTriggered)
        {
            // Optional check for CharacterController (as in your original code)
            CharacterController cc = other.GetComponent<CharacterController>();
            
            // Only proceed if the trigger is hit by the designated player object
            if (cc != null || triggerTag == "Player") // Adjust condition based on your actual player setup
            {
                hasTriggered = true; // Set flag to prevent multiple calls
                
                // 2. Start the coroutine for the delayed scene load
                StartCoroutine(DelayedSceneLoad());
            }
        }
    }

    // Coroutine to handle the delay and scene loading
    IEnumerator DelayedSceneLoad()
    {
        Debug.Log("Trigger hit! Fading out...");
        
        // ** Step 3: Implement Visual Fade Here **
        // Find and call a "FadeOut" method on your camera/fading script.
        // For example: FindObjectOfType<VRCamFade>().FadeOut(loadDelay); 
        // For now, we'll just use the delay.

        // Wait for the specified delay time
        yield return new WaitForSeconds(loadDelay);

        Debug.Log("Delay complete. Loading scene: " + sceneToLoad);
        
        // 4. Load the scene
        SceneManager.LoadScene(sceneToLoad);
    }
}