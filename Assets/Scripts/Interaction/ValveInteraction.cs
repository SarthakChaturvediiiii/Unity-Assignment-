using UnityEngine;

/// <summary>Hold the handwheel to turn it.</summary>
[RequireComponent(typeof(ValveSpinner))]
public class ValveInteraction : Interaction
{
    private ValveSpinner spinner;

    private void Awake() => spinner = GetComponent<ValveSpinner>();
    private void OnEnable() => spinner.OnRotationCompleted += Complete;
    private void OnDisable() => spinner.OnRotationCompleted -= Complete;

    public override void Press(Ray pointer)
    {
        if (Allowed()) spinner.BeginTurning();
    }

    public override void Release() => spinner.EndTurning();

    public override void ResetState()
    {
        base.ResetState();
        spinner.ResetRotation();
    }
}
