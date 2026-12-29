using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Desktop input: forwards left-button pointer events from the EventSystem to the object's IInteractable.
/// A VR adapter would call the same interface.
/// </summary>
[RequireComponent(typeof(Collider))]
public class PointerAdapter : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private IInteractable target;

    private void Awake() => target = GetComponent<IInteractable>();

    public void OnPointerDown(PointerEventData eventData)
    {
        if (IsLeft(eventData)) target?.Press(RayFrom(eventData));
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (IsLeft(eventData)) target?.Drag(RayFrom(eventData));
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (IsLeft(eventData)) target?.Release();
    }

    private static bool IsLeft(PointerEventData eventData) => eventData.button == PointerEventData.InputButton.Left;

    private static Ray RayFrom(PointerEventData eventData) =>
        eventData.pressEventCamera.ScreenPointToRay(eventData.position);
}
