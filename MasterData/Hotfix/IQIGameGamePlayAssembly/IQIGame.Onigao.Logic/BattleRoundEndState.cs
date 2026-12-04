namespace IQIGame.Onigao.Logic;

public class BattleRoundEndState : BattleBaseState
{
	public override EBattleState stateId => EBattleState.RoundEnd;

	public BattleRoundEndState(BattlePlayController playController)
		: base(playController)
	{
	}

	public override void OnInit()
	{
	}

	public override void OnEnter(EBattleState prevStateId)
	{
		playCtrl.RoundEnd(EBattleCheckType.RoundEnd);
		if (!playCtrl.ProcessConditionBlockResult())
		{
			ChangeState(EBattleState.RoundStart);
		}
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}
}
