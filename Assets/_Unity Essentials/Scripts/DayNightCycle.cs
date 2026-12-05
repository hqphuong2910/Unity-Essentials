using UnityEngine;

/// <summary>
/// Attach to a Directional Light to slowly rotate it, simulating the sun
/// moving across the sky over the course of an in-game day.
/// </summary>
[RequireComponent(typeof(Light))]
public class DayNightCycle : MonoBehaviour {

    [Header("Timing")]
    [Tooltip("How many real-world seconds a full 360° day takes.")]
    [SerializeField, Min(0.01f)]
    private float secondsPerDay = 120f;

    [Header("Rotation")]
    [Tooltip("Axis to rotate around, in world space. (1,0,0) sweeps the sun across the sky.")]
    [SerializeField]
    private Vector3 rotationAxis = Vector3.right;

    [Tooltip("Flip this if the sun moves in the wrong direction for your scene.")]
    [SerializeField]
    private bool reverseDirection = false;

    [Tooltip("Ignore Time.timeScale (useful if you pause the game but still want time to pass).")]
    [SerializeField]
    private bool useUnscaledTime = false;

    private float _degreesPerSecond;

    private void Awake() {
        RecalculateSpeed();
    }

    private void OnValidate() {
        RecalculateSpeed();
    }

    private void RecalculateSpeed() {
        secondsPerDay = Mathf.Max(0.01f, secondsPerDay);
        _degreesPerSecond = 360f / secondsPerDay;
    }

    private void Update() {
        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        float dir = reverseDirection ? -1f : 1f;

        transform.Rotate(rotationAxis, _degreesPerSecond * dir * dt, Space.World);
    }
}