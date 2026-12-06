public class Gun88mmMiniSearchState : AIBaseState
{
	public override void Begin(AIStateParam param)
	{
		RunType = StateRunType.Running;
		_unit.SetPosTeleportEnd();
		AIEventParam.SetAIToActedAndOptinEnd(_unit);
	}

	public override void End()
	{
		RunType = StateRunType.End;
	}
}
