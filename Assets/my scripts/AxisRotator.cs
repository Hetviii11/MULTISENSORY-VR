using UnityEngine;

public class AxisRotator : MonoBehaviour
{
    public enum RotationAxis
    {
        X,
        Y,
        Z
    }

    [Header("Rotation Settings")]
    public RotationAxis targetAxis = RotationAxis.Z;
    public float rotationFactor = 5f; // Degrees per call

    /// <summary>
    /// Call this method with 1 or -1 to rotate the object
    /// </summary>
    /// <param name="direction">Use 1 or -1</param>
    public void Rotate(int direction)
    {
        if (direction != 1 && direction != -1)
        {
            Debug.LogWarning("Rotate() only accepts 1 or -1");
            return;
        }

        float rotationAmount = direction * rotationFactor;

        Vector3 rotationVector = Vector3.zero;

        switch (targetAxis)
        {
            case RotationAxis.X:
                rotationVector = new Vector3(rotationAmount, 0f, 0f);
                break;

            case RotationAxis.Y:
                rotationVector = new Vector3(0f, rotationAmount, 0f);
                break;

            case RotationAxis.Z:
                rotationVector = new Vector3(0f, 0f, rotationAmount);
                break;
        }

        transform.Rotate(rotationVector, Space.Self);
    }
}
