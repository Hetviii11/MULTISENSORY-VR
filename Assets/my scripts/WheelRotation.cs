using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class WheelRotation : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 100f;
    public InputActionReference rotateWheelAction; // Assign in Inspector

    [Header("Objects to Show After 3 Rotations")]
    public GameObject heapfinal111;
    public GameObject turtleAnimation1;
    public GameObject fishnet111111;
    public GameObject plastic2;
    // --- NEW OBJECTS ADDED ---
    public GameObject plastic22;
    public GameObject plastic33;
    public GameObject heapfishnet;
    // -------------------------

    [Header("Conversation Audio Settings")]
    public AudioSource audioSource; // Assign your AudioSource in Inspector
    public AudioClip[] conversationClips; // Array of audio clips for conversation
    public float initialDelay = 5f;    // Delay before starting conversation
    public float pauseBetweenClips = 1f; // Pause between each audio clip

    private float accumulatedRotation = 0f;
    private int fullRotations = 0;
    private bool objectsShown = false;
    private int currentClipIndex = 0;
    private bool conversationStarted = false;

    void Start()
    {
        // Hide all original target objects at the start
        if (heapfinal111 != null) heapfinal111.SetActive(false);
        if (turtleAnimation1 != null) turtleAnimation1.SetActive(false);
        if (fishnet111111 != null) fishnet111111.SetActive(false);
        if (plastic2 != null) plastic2.SetActive(false);

        // --- HIDE NEW OBJECTS AT START ---
        if (plastic22 != null) plastic22.SetActive(false);
        if (plastic33 != null) plastic33.SetActive(false);
        if (heapfishnet != null) heapfishnet.SetActive(false);
        // ---------------------------------

        // Make sure AudioSource doesn't play on awake
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
        }
    }

    void OnEnable()  => rotateWheelAction?.action.Enable();
    void OnDisable() => rotateWheelAction?.action.Disable();

    void Update()
    {
        if (rotateWheelAction == null || rotateWheelAction.action == null) return;

        // Read joystick horizontal axis (X)
        // Using ReadValue<Vector2>().x assumes the input action provides a 2D vector (like a joystick or trackpad).
        float input = rotateWheelAction.action.ReadValue<Vector2>().x;

        // Rotate the wheel
        float rotationAmount = input * rotationSpeed * Time.deltaTime;
        // Assuming the wheel rotates around the Z-axis in local space (Vector3.forward)
        transform.Rotate(Vector3.forward * rotationAmount);

        // Track total degrees rotated (using absolute value for rotation regardless of direction)
        accumulatedRotation += Mathf.Abs(rotationAmount);

        // Check for full rotations (360 degrees)
        if (accumulatedRotation >= 360f)
        {
            accumulatedRotation -= 360f;
            fullRotations++;
            Debug.Log("Full Rotations: " + fullRotations);
        }

        // After 3 full rotations, show all objects
        if (!objectsShown && fullRotations >= 3)
        {
            ShowObjects();
            objectsShown = true;
        }
    }

    private void ShowObjects()
    {
        // Show original objects
        if (heapfinal111 != null) heapfinal111.SetActive(true);
        if (turtleAnimation1 != null) turtleAnimation1.SetActive(true);
        if (fishnet111111 != null) fishnet111111.SetActive(true);
        if (plastic2 != null) plastic2.SetActive(true);

        // --- SHOW NEW OBJECTS ---
        if (plastic22 != null) plastic22.SetActive(true);
        if (plastic33 != null) plastic33.SetActive(true);
        if (heapfishnet != null) heapfishnet.SetActive(true);
        // ------------------------

        Debug.Log("All objects shown after 3 full rotations!");

        // Start conversation after delay
        StartConversation();
    }

    private void StartConversation()
    {
        if (audioSource != null && conversationClips != null && conversationClips.Length > 0 && !conversationStarted)
        {
            conversationStarted = true;
            StartCoroutine(PlayConversation());
            Debug.Log($"Conversation will start in {initialDelay} seconds...");
        }
    }

    private IEnumerator PlayConversation()
    {
        // Wait for initial delay
        yield return new WaitForSeconds(initialDelay);

        // Play each audio clip in sequence
        for (int i = 0; i < conversationClips.Length; i++)
        {
            currentClipIndex = i;
            
            if (conversationClips[i] != null)
            {
                audioSource.clip = conversationClips[i];
                audioSource.Play();
                Debug.Log($"Playing conversation clip {i + 1}/{conversationClips.Length}");

                // Wait for the current clip to finish
                yield return new WaitForSeconds(conversationClips[i].length);

                // Pause between clips (except after the last one)
                if (i < conversationClips.Length - 1)
                {
                    yield return new WaitForSeconds(pauseBetweenClips);
                }
            }
        }

        Debug.Log("Conversation completed!");
        OnConversationComplete();
    }

    private void OnConversationComplete()
    {
        // Add any logic you want to execute after conversation ends
        Debug.Log("All conversation clips have finished playing.");
    }
}