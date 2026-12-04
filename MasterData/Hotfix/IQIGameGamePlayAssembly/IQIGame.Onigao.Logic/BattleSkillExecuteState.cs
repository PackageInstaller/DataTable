namespace IQIGame.Onigao.Logic;

public class BattleSkillExecuteState : BattleBaseSkillState
{
	public override EBattleSkillState stateId => EBattleSkillState.SkillExecute;

	public BattleSkillExecuteState(BattleTurnController turnController)
		: base(turnController)
	{
	}

	public override void OnInit()
	{
	}

	public override void OnEnter(EBattleSkillState prevStateId)
	{
		turnCtrl.ExecuteCurrentSkill();
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}
}
