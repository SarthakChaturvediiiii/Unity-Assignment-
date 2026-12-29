using System;

// The shape of procedure.json.

[Serializable]
public class ProcedureData
{
    public string procedureName;
    public ProcedureStep[] steps;
}

[Serializable]
public class ProcedureStep
{
    public string id;
    public string action;
    public string description;
    public bool required = true;
    public StepTarget target;
}

[Serializable]
public class StepTarget
{
    public float degrees;
}
