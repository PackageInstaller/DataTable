namespace BlackJack.ProjectU.Common;

public class BattleEventOnBuffSpread : BattleEvent
{
	public int SpreadCategoryId => (int)m_params[0];

	public int SpreadCount => (int)m_params[1];

	public BattleEventOnBuffSpread(int p1, int p2)
	{
		m_type = BattleEventType.BattleEventType_OnBuffSpread;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
