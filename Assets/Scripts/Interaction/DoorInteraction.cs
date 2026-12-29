using UnityEngine;

/// <summary>
/// Sliding guard door. Opening is always free; closing it is the procedure action.
/// </summary>
public class DoorInteraction : Interaction
{
    private enum State { Closed, Opening, Open, Closing }

    [Tooltip("Local offset from the closed to the open position")]
    [SerializeField] private Vector3 openOffset = new(0.86f, 0f, 0f);
    [SerializeField] private float duration = 0.8f;

    private State state = State.Closed;
    private Vector3 closedLocalPosition;

    public bool IsOpen => state == State.Open;

    private void Awake() => closedLocalPosition = transform.localPosition;

    public override void Press(Ray pointer)
    {
        if (state == State.Closed)
        {
            // Once the guard is confirmed closed, reopening counts as a repeated step.
            if (IsDone) Allowed();
            else Slide(State.Opening, State.Open, closedLocalPosition + openOffset);
        }
        else if (state == State.Open && Allowed())
        {
            Slide(State.Closing, State.Closed, closedLocalPosition);
        }
    }

    public override void ResetState()
    {
        base.ResetState();
        state = State.Closed;
        transform.localPosition = closedLocalPosition;
    }

    private void Slide(State moving, State end, Vector3 localTarget)
    {
        state = moving;
        Vector3 target = transform.parent.TransformPoint(localTarget);
        StartCoroutine(MoveTo(transform, target, duration, () =>
        {
            state = end;
            if (end == State.Closed) Complete();
        }));
    }
}
