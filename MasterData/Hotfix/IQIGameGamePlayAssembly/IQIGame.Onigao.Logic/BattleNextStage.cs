namespace IQIGame.Onigao.Logic;

public class BattleNextStage : BattleBaseState
{
	public override EBattleState stateId => EBattleState.NextStage;

	public BattleNextStage(BattlePlayController playController)
		: base(playController)
	{
	}

	public override void OnInit()
	{
	}

	public override void OnEnter(EBattleState prevStateId)
	{
		if (prevStateId != EBattleState.RoundEnd && prevStateId != EBattleState.NextWave)
		{
			playCtrl.RoundEnd(EBattleCheckType.RoundEnd | EBattleCheckType.NextStage);
		}
		if (playCtrl.ProcessConditionBlockResult(EBattleConditionResult.RedSuccess | EBattleConditionResult.NextWave | EBattleConditionResult.NextStage))
		{
			return;
		}
		if (playCtrl.teamCtrl.NextMonsterStage())
		{
			EBattleConditionResult eBattleConditionResult = playCtrl.condCtrl.RecheckSuccessAfterTeamChange();
			if ((eBattleConditionResult & EBattleConditionResult.BlueSuccess) != 0)
			{
				playCtrl.EndBattle(1);
			}
			else if ((eBattleConditionResult & EBattleConditionResult.RedSuccess) != 0)
			{
				playCtrl.EndBattle(0);
			}
			else
			{
				ChangeState(EBattleState.RoundStart);
			}
		}
		else
		{
			playCtrl.EndBattle(0);
		}
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}

	public override bool IsNextStateValid(EBattleState nextId)
	{
		if (nextId != EBattleState.End)
		{
			return nextId == EBattleState.RoundStart;
		}
		return true;
	}
}
