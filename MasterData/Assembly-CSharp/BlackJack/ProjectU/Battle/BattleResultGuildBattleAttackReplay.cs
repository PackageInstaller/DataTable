namespace BlackJack.ProjectU.Battle;

public class BattleResultGuildBattleAttackReplay : BattleResultBase
{
	protected override void OnStartResult()
	{
		m_collection.returnTarget = EReturnTarget.Camp;
		m_collection.result = 0;
		m_collection.needSkipExceptWinLose = true;
		base.OnStartResult();
		HandleResult();
	}
}
