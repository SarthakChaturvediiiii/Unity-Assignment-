using UnityEngine;

/// <summary>Click the helmet: it flies to the trainee's head and is worn.</summary>
public class HelmetInteraction : Interaction
{
    [SerializeField] private Transform headSocket;
    [SerializeField] private GameObject visual;
    [SerializeField] private Collider hitArea;
    [SerializeField] private float duration = 0.6f;

    private Vector3 home;
    private bool isMoving;

    public bool IsMoving => isMoving;

    private void Awake() => home = transform.position;

    public override void Press(Ray pointer)
    {
        if (isMoving || !Allowed()) return;

        isMoving = true;
        StartCoroutine(MoveTo(transform, headSocket.position, duration, Wear));
    }

    public override void ResetState()
    {
        base.ResetState();
        isMoving = false;
        transform.position = home;
        visual.SetActive(true);
        hitArea.enabled = true;
    }

    private void Wear()
    {
        isMoving = false;
        visual.SetActive(false);
        hitArea.enabled = false;
        Complete();
    }
}
