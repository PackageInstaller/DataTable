public class BattleSelectMultiRaidBuffState : BattleBaseState
{
	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.End;
	}

	public override void End()
	{
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
	}
}
