using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class BattleBaseState : FSMState<EBattleState, int>
{
	protected BattlePlayController playCtrl { get; private set; }

	public override EBattleState stateId { get; }

	protected BattleBaseState(BattlePlayController playController)
	{
		playCtrl = playController;
	}

	public override void OnInit()
	{
	}

	public override bool IsNextStateValid(EBattleState nextId)
	{
		return true;
	}

	public override void OnEnter(EBattleState prevStateId)
	{
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}
}
