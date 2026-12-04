namespace IQIGame.Onigao.Logic;

public class BattleEndState : BattleBaseState
{
	public override EBattleState stateId => EBattleState.End;

	public BattleEndState(BattlePlayController playController)
		: base(playController)
	{
	}

	public override void OnInit()
	{
	}

	public override void OnEnter(EBattleState prevStateId)
	{
	}

	public override void OnEvent(int eventId, params object[] args)
	{
		base.OnEvent(eventId, args);
		if (eventId == 1000000)
		{
			int nSuccessTeam = (int)args[0];
			playCtrl.battle.BattleEnd(nSuccessTeam);
		}
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}
}
