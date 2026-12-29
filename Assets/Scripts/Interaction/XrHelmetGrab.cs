using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// VR: grab the helmet and let go of it near your head to wear it.
[RequireComponent(typeof(XRGrabInteractable), typeof(HelmetInteraction))]
public class XrHelmetGrab : MonoBehaviour
{
    [SerializeField] private Transform head;
    [SerializeField] private float wearDistance = 0.45f;

    private XRGrabInteractable grab;
    private HelmetInteraction helmet;
    private Vector3 homePosition;
    private Quaternion homeRotation;

    private void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        helmet = GetComponent<HelmetInteraction>();
        homePosition = transform.position;
        homeRotation = transform.rotation;
    }

    private void OnEnable() => grab.selectExited.AddListener(LetGo);
    private void OnDisable() => grab.selectExited.RemoveListener(LetGo);

    private void LetGo(SelectExitEventArgs args) => StartCoroutine(WearOrPutBack());

    private IEnumerator WearOrPutBack()
    {
        // Give the toolkit one frame to finish releasing it.
        yield return null;

        transform.rotation = homeRotation;
        if (Vector3.Distance(transform.position, head.position) <= wearDistance) helmet.Press(default);
        if (!helmet.IsMoving) transform.position = homePosition;
    }
}
