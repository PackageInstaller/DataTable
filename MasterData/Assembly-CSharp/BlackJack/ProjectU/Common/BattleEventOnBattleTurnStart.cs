namespace BlackJack.ProjectU.Common;

public class BattleEventOnBattleTurnStart : BattleEvent
{
	public int Turn => (int)m_params[0];

	public BattleEventOnBattleTurnStart(int _1)
	{
		m_type = BattleEventType.BattleEventType_OnBattleTurnStart;
		m_params[0] = _1;
	}
}
