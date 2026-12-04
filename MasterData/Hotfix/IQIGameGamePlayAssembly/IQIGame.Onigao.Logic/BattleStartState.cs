namespace IQIGame.Onigao.Logic;

public class BattleStartState : BattleBaseState
{
	public override EBattleState stateId => EBattleState.Start;

	public BattleStartState(BattlePlayController playController)
		: base(playController)
	{
	}

	public override void OnInit()
	{
	}

	public override void OnEnter(EBattleState prevStateId)
	{
		playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_BattleStart);
		ChangeState(EBattleState.RoundStart);
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}
}
