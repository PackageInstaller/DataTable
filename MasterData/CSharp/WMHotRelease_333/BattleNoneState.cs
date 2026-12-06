public class BattleNoneState : BattleBaseState
{
	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.End;
	}

	public override void End()
	{
	}
}
