# Safety Check Trainer

**Unity 6000.3.10f1**, URP. Input System, Cinemachine, XR Interaction Toolkit 3.7.0.

## How to run

1. Run `My project.exe` from the build, or open `Assets/Scenes/Workshop.unity` and press Play.
2. Click the helmet. Click the guard door open and drag the block onto the blue clamp.
3. Click the door closed, then hold the handwheel until the ring is full.
4. Press **Start Machine** to see the result. **Reset** starts over. Hold the right mouse button to look around.

Wrong order, repeated steps and an early Start each count as a mistake. Up to 2 mistakes is a pass. Steps come from `StreamingAssets/procedure.json`.

**XR helmet grab:** open `Assets/Scenes/WorkshopXR.unity` and press Play. Hold Space and move the mouse to aim at the helmet, hold G to grab, let go to wear it.

## Scripts

| Script | What it does |
|---|---|
| `GameManager` | Runs the session: allows or blocks actions, counts mistakes and time |
| `AudioManager` | Plays the step and warning sounds |
| `Procedure` | Knows which steps are done and which is next |
| `ProcedureData` | Shape of `procedure.json` |
| `ProcedureLoader` | Reads the file and reports what is wrong with it |
| `HudView` / `HudPresenter` | Show the UI / connect it to the game |
| `IInteractable`, `PointerAdapter` | What an input can do / the only mouse input code |
| `Interaction` | Base class for one procedure action |
| `HelmetInteraction`, `DoorInteraction` | Wear the helmet / slide the guard door |
| `WorkpieceInteraction`, `ValveInteraction` | Drag and snap the block / hold to turn the wheel |
| `XrHelmetGrab` | Wear the helmet by grabbing it in XR |
| `ValveSpinner` | Turns the handwheel and reports progress |

Patterns: state machine (game and door states), observer (events), MVP (HUD), one singleton (`GameManager`).

## ValveSpinner fixes

- `deltaTime` was applied twice, so speed depended on frame rate.
- Progress read the wrapping `localEulerAngles.y`; it now adds up the angle turned and clamps at the target.
- The completed event fired every frame; it now fires once.
- `EndTurning` did not stop the wheel.
- Reset used zero rotation instead of the starting rotation.

## Profiler finding

The HUD timer built a new string 5 times a second for a clock that changes once a second.
**Optimisation:** update the text only when the second changes (45 allocations per recording down to 10). Details in [Docs/profiler.md](Docs/profiler.md).

<img src="Docs/profiler-finding.png" width="650" alt="Profiler showing 72 B allocated by the timer">

## Known limitations

- In XR only the helmet is grabbed with a controller; the other steps use the mouse, and the screen HUD would not show in a headset.
- The Windows build contains the desktop scene only. No automated tests.
- The workpiece and clamp are primitives, as no models were supplied.

## VR adaptation

Add a controller adapter that calls `IInteractable`, so the interaction scripts stay as they are. Use XR grab for the helmet and block, with a socket on the clamp. Move the HUD to a world-space panel near the machine, and add haptics to warnings.

## What to profile on standalone VR

1. **GPU cost per eye:** bloom and other post-processing, shadows, MSAA and render scale, against a 72 Hz budget (13.9 ms).
2. **Draw calls:** about 90 batches and 135k triangles now; the CNC model's many materials are the first thing to merge.
