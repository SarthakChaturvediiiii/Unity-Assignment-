using UnityEngine;

/// <summary>
/// What an input source (mouse today, VR controller later) can do to an object.
/// The ray is the pointer: a camera ray for the mouse, a controller ray in VR.
/// </summary>
public interface IInteractable
{
    void Press(Ray pointer);
    void Drag(Ray pointer);
    void Release();
}
