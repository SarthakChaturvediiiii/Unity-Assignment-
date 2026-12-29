using System;
using System.IO;
using System.Linq;
using UnityEngine;

public enum GameState { Loading, Running, ReadyToStart, Finished, Broken }

// Runs the session: loads the procedure, checks each action, counts mistakes and time.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private Interaction[] interactions;
    [SerializeField] private ValveSpinner valve;
    [SerializeField] private string fileName = "procedure.json";
    [SerializeField] private int allowedMistakes = 2;

    public event Action Changed;
    public event Action StepDone;
    public event Action<string> Warned;

    public GameState State { get; private set; }
    public Procedure Procedure { get; private set; }
    public string LoadError { get; private set; }
    public int Mistakes { get; private set; }
    public bool Passed => Mistakes <= allowedMistakes;
    public float Seconds => (State == GameState.Finished ? endTime : Time.time) - startTime;

    private float startTime;
    private float endTime;

    private void Awake()
    {
        Instance = this;

        foreach (Interaction interaction in interactions)
        {
            interaction.Gate = CanDo;
            interaction.Completed += FinishStep;
        }
    }

    private void Start() => Load();

    private void OnDestroy()
    {
        foreach (Interaction interaction in interactions)
        {
            if (interaction != null) interaction.Completed -= FinishStep;
        }
    }

    public void Restart()
    {
        foreach (Interaction interaction in interactions) interaction.ResetState();
        Load();
    }

    public void StartMachine()
    {
        if (State == GameState.Running)
        {
            AddMistake("Start is locked. Finish the safety steps first.");
        }
        else if (State == GameState.ReadyToStart)
        {
            endTime = Time.time;
            State = GameState.Finished;
            StepDone?.Invoke();
            Changed?.Invoke();
        }
    }

    private void Load()
    {
        Mistakes = 0;
        startTime = Time.time;
        Procedure = null;

        string path = Path.Combine(Application.streamingAssetsPath, fileName);
        string[] knownActions = interactions.Select(interaction => interaction.ActionId).ToArray();

        if (ProcedureLoader.TryLoad(path, knownActions, out ProcedureData data, out string error))
        {
            Procedure = new Procedure(data.steps);
            SetValveTarget(data);
            State = GameState.Running;
        }
        else
        {
            LoadError = error;
            State = GameState.Broken;
        }

        Changed?.Invoke();
    }

    private void SetValveTarget(ProcedureData data)
    {
        foreach (ProcedureStep step in data.steps)
        {
            if (step.target != null && step.target.degrees > 0f) valve.SetTarget(step.target.degrees);
        }
    }

    private bool CanDo(string action)
    {
        if (State != GameState.Running && State != GameState.ReadyToStart) return false;
        if (Procedure.CanDo(action)) return true;

        if (Procedure.IsDone(action)) AddMistake("That step is already done.");
        else if (!Procedure.Has(action) || Procedure.Current == null) AddMistake("That is not part of this procedure.");
        else AddMistake("Wrong step. First: " + Procedure.Current.description);

        return false;
    }

    private void FinishStep(string action)
    {
        Procedure.MarkDone(action);
        StepDone?.Invoke();
        if (Procedure.IsComplete) State = GameState.ReadyToStart;
        Changed?.Invoke();
    }

    private void AddMistake(string message)
    {
        Mistakes++;
        Warned?.Invoke(message);
        Changed?.Invoke();
    }
}
