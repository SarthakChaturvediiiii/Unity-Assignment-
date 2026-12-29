using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Base for one procedure action. It knows how to move things, not the step order:
/// the procedure sets Gate to allow or block, and listens to Completed.
/// </summary>
public abstract class Interaction : MonoBehaviour, IInteractable
{
    [Tooltip("Must match the action name in procedure.json")]
    [SerializeField] private string actionId;

    public string ActionId => actionId;

    /// <summary>Returns false to block the action. Null allows everything.</summary>
    public Func<string, bool> Gate { get; set; }

    public event Action<string> Completed;

    public bool IsDone { get; private set; }

    public virtual void Press(Ray pointer) { }
    public virtual void Drag(Ray pointer) { }
    public virtual void Release() { }

    public virtual void ResetState()
    {
        StopAllCoroutines();
        IsDone = false;
    }

    protected bool Allowed() => Gate == null || Gate(actionId);

    protected void Complete()
    {
        IsDone = true;
        Completed?.Invoke(actionId);
    }

    protected static IEnumerator MoveTo(Transform item, Vector3 target, float duration, Action done = null)
    {
        Vector3 start = item.position;
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            item.position = Vector3.Lerp(start, target, Mathf.SmoothStep(0f, 1f, time / duration));
            yield return null;
        }

        item.position = target;
        done?.Invoke();
    }
}
