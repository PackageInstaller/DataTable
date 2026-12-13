namespace BlackJack.ProjectU.Common;

public class BattleEventOnBattleTurnEnd : BattleEvent
{
	public int Turn => (int)m_params[0];

	public BattleEventOnBattleTurnEnd(int _1)
	{
		m_type = BattleEventType.BattleEventType_OnBattleTurnEnd;
		m_params[0] = _1;
	}
}
