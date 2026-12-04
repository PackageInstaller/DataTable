namespace IQIGame.Onigao.Logic;

public class BattleTurnStartState : BattleBaseState
{
	public override EBattleState stateId => EBattleState.TurnStart;

	public BattleTurnStartState(BattlePlayController playController)
		: base(playController)
	{
	}

	public override void OnInit()
	{
	}

	public override void OnEnter(EBattleState prevStateId)
	{
		playCtrl.TurnStart();
		if (!playCtrl.ProcessConditionBlockResult())
		{
			ChangeState(EBattleState.Turn);
		}
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}
}
