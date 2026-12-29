using System;
using System.Collections.Generic;
using System.Linq;

// Keeps track of which steps are done and which one comes next.
public class Procedure
{
    private readonly ProcedureStep[] steps;
    private readonly HashSet<string> done = new();

    public Procedure(ProcedureStep[] steps) => this.steps = steps;

    public int Total => steps.Length;
    public ProcedureStep Current => steps.FirstOrDefault(step => !done.Contains(step.action));
    public int CurrentNumber => Array.IndexOf(steps, Current) + 1;
    public bool IsComplete => steps.All(step => !step.required || done.Contains(step.action));

    public bool Has(string action) => steps.Any(step => step.action == action);
    public bool IsDone(string action) => done.Contains(action);
    public void MarkDone(string action) => done.Add(action);

    // Only the next step is allowed. Optional steps may be skipped.
    public bool CanDo(string action)
    {
        foreach (ProcedureStep step in steps)
        {
            if (done.Contains(step.action)) continue;
            if (step.action == action) return true;
            if (step.required) return false;
        }

        return false;
    }
}
