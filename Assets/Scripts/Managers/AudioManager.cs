using UnityEngine;

// One sound for a correct step, a different one for a mistake.
[RequireComponent(typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioClip stepSound;
    [SerializeField] private AudioClip warningSound;

    private AudioSource source;
    private GameManager game;

    private void Awake() => source = GetComponent<AudioSource>();

    private void Start()
    {
        game = GameManager.Instance;
        game.StepDone += PlayStep;
        game.Warned += PlayWarning;
    }

    private void OnDestroy()
    {
        if (game == null) return;

        game.StepDone -= PlayStep;
        game.Warned -= PlayWarning;
    }

    private void PlayStep() => source.PlayOneShot(stepSound);
    private void PlayWarning(string message) => source.PlayOneShot(warningSound);
}
