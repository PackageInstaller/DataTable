namespace IQIGame.Onigao.Logic;

public sealed class BattleTurnEndState : BattleBaseState
{
	public override EBattleState stateId => EBattleState.TurnEnd;

	public BattleTurnEndState(BattlePlayController playController)
		: base(playController)
	{
	}

	public override void OnEnter(EBattleState prevStateId)
	{
		playCtrl.TurnEnd(EBattleCheckType.TurnEnd);
		if (playCtrl.ProcessConditionBlockResult())
		{
			return;
		}
		bool flag = playCtrl.queueCtrl.TryNextTurn();
		if (flag)
		{
			playCtrl.condCtrl.TryCheckCondition(EBattleCheckType.TurnStart, playCtrl.queueCtrl.current.unit);
			if (playCtrl.ProcessConditionBlockResult())
			{
				return;
			}
		}
		ChangeState(flag ? EBattleState.TurnStart : EBattleState.RoundEnd);
	}
}
