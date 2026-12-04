using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public class BattleBaseSkillState : FSMState<EBattleSkillState, int>
{
	protected BattleTurnController turnCtrl { get; private set; }

	public override EBattleSkillState stateId { get; }

	protected BattleBaseSkillState(BattleTurnController turnController)
	{
		turnCtrl = turnController;
	}

	public override void OnInit()
	{
	}

	public override bool IsNextStateValid(EBattleSkillState nextId)
	{
		return true;
	}

	public override void OnEnter(EBattleSkillState prevStateId)
	{
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}
}
