using UnityEngine;

/// <summary>Drag the workpiece to the clamp; it snaps when the pointer is near and the guard is open.</summary>
public class WorkpieceInteraction : Interaction
{
    [SerializeField] private Transform snapPoint;
    [SerializeField] private DoorInteraction door;
    [Tooltip("How close the pointer ray must pass to the clamp, in metres")]
    [SerializeField] private float snapRadius = 0.2f;
    [SerializeField] private float returnDuration = 0.3f;

    private Vector3 home;
    private float holdDistance;
    private bool isHeld;
    private bool isSnapped;

    private void Awake() => home = transform.position;

    public override void Press(Ray pointer)
    {
        if (!Allowed() || IsDone) return;

        StopAllCoroutines();
        isHeld = true;
        holdDistance = Vector3.Distance(pointer.origin, transform.position);
    }

    public override void Drag(Ray pointer)
    {
        if (!isHeld) return;

        float missBy = Vector3.Cross(pointer.direction, snapPoint.position - pointer.origin).magnitude;
        isSnapped = door.IsOpen && missBy <= snapRadius;
        transform.position = isSnapped ? snapPoint.position : pointer.GetPoint(holdDistance);
    }

    public override void Release()
    {
        if (!isHeld) return;
        isHeld = false;

        if (isSnapped) Complete();
        else StartCoroutine(MoveTo(transform, home, returnDuration));
    }

    public override void ResetState()
    {
        base.ResetState();
        isHeld = false;
        isSnapped = false;
        transform.position = home;
    }
}
