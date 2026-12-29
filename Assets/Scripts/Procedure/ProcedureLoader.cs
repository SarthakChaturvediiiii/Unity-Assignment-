using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class ProcedureLoader
{
    // Returns false with a message for the screen; never throws.
    public static bool TryLoad(string path, ICollection<string> knownActions, out ProcedureData data, out string error)
    {
        data = null;

        try
        {
            if (!File.Exists(path))
            {
                error = "procedure.json was not found.";
                return false;
            }

            data = JsonUtility.FromJson<ProcedureData>(File.ReadAllText(path));
        }
        catch (Exception exception)
        {
            error = "procedure.json could not be read: " + exception.Message;
            return false;
        }

        error = FindProblem(data, knownActions);
        return error == null;
    }

    private static string FindProblem(ProcedureData data, ICollection<string> knownActions)
    {
        if (data?.steps == null || data.steps.Length == 0) return "procedure.json has no steps.";

        var seen = new HashSet<string>();
        for (int i = 0; i < data.steps.Length; i++)
        {
            ProcedureStep step = data.steps[i];
            int number = i + 1;

            if (step == null || string.IsNullOrWhiteSpace(step.action) || string.IsNullOrWhiteSpace(step.description))
                return $"Step {number} is empty or has no action or description.";

            if (!knownActions.Contains(step.action)) return $"Step {number} has an unknown action: {step.action}";
            if (!seen.Add(step.action)) return $"Step {number} repeats the action: {step.action}";
        }

        return data.steps.Any(step => step.required) ? null : "procedure.json has no required steps.";
    }
}
