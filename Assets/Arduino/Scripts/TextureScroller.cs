using UnityEngine;

public class TextureScroller : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("The speed of animation in X and Y directions.")]
    public Vector2 scrollSpeed = new Vector2(0.1f, 0.1f);

    [Tooltip("The name of the texture property to animate (usually _MainTex).")]
    public string texturePropertyName = "_MainTex";

    private Renderer _renderer;
    private Vector2 _currentOffset;

    void Start()
    {
        // Cache the renderer component to improve performance
        _renderer = GetComponent<Renderer>();
    }

    void Update()
    {
        // Calculate the new offset based on time and speed
        // We accumulate the offset so the movement is smooth
        _currentOffset += scrollSpeed * Time.deltaTime;

        // Apply the offset to the material
        if (_renderer != null)
        {
            _renderer.material.SetTextureOffset(texturePropertyName, _currentOffset);
        }
    }
}