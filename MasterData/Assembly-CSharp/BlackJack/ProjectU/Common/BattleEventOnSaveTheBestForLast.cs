namespace BlackJack.ProjectU.Common;

public class BattleEventOnSaveTheBestForLast : BattleEvent
{
	public BattleSouShenCard Card => (BattleSouShenCard)m_params[0];

	public int Cost => (int)m_params[1];

	public BattleEventOnSaveTheBestForLast(BattleSouShenCard _1, int _1)
	{
		m_type = BattleEventType.BattleEventType_SouShen_OnSaveTheBestForLast;
		m_params[0] = _1;
		m_params[1] = _1;
	}
}
