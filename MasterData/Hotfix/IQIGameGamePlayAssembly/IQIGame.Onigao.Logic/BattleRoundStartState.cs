namespace IQIGame.Onigao.Logic;

public class BattleRoundStartState : BattleBaseState
{
	public override EBattleState stateId => EBattleState.RoundStart;

	public BattleRoundStartState(BattlePlayController playController)
		: base(playController)
	{
	}

	public override void OnInit()
	{
	}

	public override void OnEnter(EBattleState prevStateId)
	{
		playCtrl.RoundStart();
		if (!playCtrl.ProcessConditionBlockResult())
		{
			bool flag = playCtrl.queueCtrl.TryNextTurn();
			playCtrl.condCtrl.TryCheckCondition(EBattleCheckType.TurnStart, playCtrl.queueCtrl.current?.unit);
			if (!playCtrl.ProcessConditionBlockResult())
			{
				ChangeState(flag ? EBattleState.TurnStart : EBattleState.RoundEnd);
			}
		}
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}
}
