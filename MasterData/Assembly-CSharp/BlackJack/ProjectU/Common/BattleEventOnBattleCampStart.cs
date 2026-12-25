namespace BlackJack.ProjectU.Common;

public class BattleEventOnBattleCampStart : BattleEvent
{
	public int Turn => (int)m_params[0];

	public BattleCamp Camp => (BattleCamp)m_params[1];

	public BattleEventOnBattleCampStart(int p1, BattleCamp p2)
	{
		m_type = BattleEventType.BattleEventType_OnBattleCampStart;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
