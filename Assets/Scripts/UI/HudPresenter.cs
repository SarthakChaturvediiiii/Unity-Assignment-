using System.Collections;
using UnityEngine;

// Connects the Game Manager to the HUD.
public class HudPresenter : MonoBehaviour
{
    [SerializeField] private HudView view;

    private GameManager game;

    private void Start()
    {
        game = GameManager.Instance;
        game.Changed += Refresh;
        game.Warned += view.ShowWarning;
        view.StartClicked += game.StartMachine;
        view.ResetClicked += Restart;

        Refresh();
        StartCoroutine(UpdateTimer());
    }

    private void OnDestroy()
    {
        if (game == null) return;

        game.Changed -= Refresh;
        game.Warned -= view.ShowWarning;
        view.StartClicked -= game.StartMachine;
        view.ResetClicked -= Restart;
    }

    private void Restart()
    {
        view.ShowWarning("");
        game.Restart();
    }

    private void Refresh()
    {
        view.ShowError(game.State == GameState.Broken ? game.LoadError : null);
        view.ShowSummary(game.State == GameState.Finished ? Summary() : null);
        view.ShowStep(StepLine());
        view.ShowMistakes(game.Mistakes);
        view.SetStartUnlocked(game.State is GameState.ReadyToStart or GameState.Finished);
        view.ShowTime(game.State == GameState.Broken ? 0f : game.Seconds);
    }

    private string StepLine()
    {
        if (game.State == GameState.ReadyToStart) return "All safety steps done. Press Start Machine.";
        if (game.State == GameState.Finished) return "Machine started.";
        if (game.State == GameState.Broken) return "Procedure not loaded.";

        Procedure procedure = game.Procedure;
        return $"Step {procedure.CurrentNumber} of {procedure.Total}: {procedure.Current.description}";
    }

    private string Summary() =>
        $"{(game.Passed ? "PASS" : "FAIL")}\n\nTime: {HudView.FormatTime(game.Seconds)}\nMistakes: {game.Mistakes}";

    private IEnumerator UpdateTimer()
    {
        var wait = new WaitForSeconds(0.2f);
        while (true)
        {
            if (game.State is GameState.Running or GameState.ReadyToStart) view.ShowTime(game.Seconds);
            yield return wait;
        }
    }
}
