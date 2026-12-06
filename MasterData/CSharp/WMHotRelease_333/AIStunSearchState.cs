public class AIStunSearchState : AIBaseState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}
}
