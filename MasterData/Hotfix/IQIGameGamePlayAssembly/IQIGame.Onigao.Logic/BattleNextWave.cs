namespace IQIGame.Onigao.Logic;

public class BattleNextWave : BattleBaseState
{
	public override EBattleState stateId => EBattleState.NextWave;

	public BattleNextWave(BattlePlayController playController)
		: base(playController)
	{
	}

	public override void OnInit()
	{
	}

	public override void OnEnter(EBattleState prevStateId)
	{
		if (prevStateId != EBattleState.RoundEnd)
		{
			playCtrl.RoundEnd(EBattleCheckType.RoundEnd | EBattleCheckType.NextWave);
		}
		if (playCtrl.ProcessConditionBlockResult(EBattleConditionResult.RedSuccess | EBattleConditionResult.NextWave))
		{
			return;
		}
		if (playCtrl.teamCtrl.NextMonsterWave())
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
}
