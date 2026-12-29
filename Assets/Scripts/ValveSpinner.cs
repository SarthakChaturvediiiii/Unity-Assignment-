using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Turns the handwheel while held, until it reaches the target angle.
/// The component is only enabled while turning, so Update costs nothing the rest of the time.
/// </summary>
public class ValveSpinner : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private Transform handwheel;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float targetRotationDegrees = 180f;

    [Header("Feedback")]
    [SerializeField] private UnityEvent<float> progressChanged = new();

    [Header("Runtime State")]
    [SerializeField] private float progress;

    private float accumulatedRotation;
    private bool isCompleted;
    private Quaternion startRotation;

    public event Action OnRotationCompleted;

    public float Progress => progress;
    public UnityEvent<float> ProgressChanged => progressChanged;

    private void Awake()
    {
        if (handwheel == null)
        {
            handwheel = transform;
        }

        startRotation = handwheel.localRotation;
        enabled = false;
    }

    private void Update()
    {
        // Never turn past the target.
        float step = Mathf.Min(rotationSpeed * Time.deltaTime, targetRotationDegrees - accumulatedRotation);

        // Positive rotation around local Y is clockwise seen from above.
        handwheel.Rotate(Vector3.up, step, Space.Self);

        // Track the total ourselves: Euler angles wrap at 360 and depend on the start rotation.
        accumulatedRotation += step;
        SetProgress(accumulatedRotation / targetRotationDegrees);

        if (accumulatedRotation >= targetRotationDegrees - 0.001f)
        {
            isCompleted = true;
            EndTurning();
            OnRotationCompleted?.Invoke();
        }
    }

    public void SetTarget(float degrees) => targetRotationDegrees = degrees;

    public void BeginTurning()
    {
        if (!isCompleted)
        {
            enabled = true;
        }
    }

    public void EndTurning()
    {
        enabled = false;
    }

    public void ResetRotation()
    {
        EndTurning();
        isCompleted = false;
        accumulatedRotation = 0f;
        SetProgress(0f);

        if (handwheel != null)
        {
            handwheel.localRotation = startRotation;
        }
    }

    private void SetProgress(float value)
    {
        progress = Mathf.Clamp01(value);
        progressChanged.Invoke(progress);
    }
}
