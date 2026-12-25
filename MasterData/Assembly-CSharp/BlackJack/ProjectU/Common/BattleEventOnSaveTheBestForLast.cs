namespace BlackJack.ProjectU.Common;

public class BattleEventOnSaveTheBestForLast : BattleEvent
{
	public BattleSouShenCard Card => (BattleSouShenCard)m_params[0];

	public int Cost => (int)m_params[1];

	public BattleEventOnSaveTheBestForLast(BattleSouShenCard p1, int p2)
	{
		m_type = BattleEventType.BattleEventType_SouShen_OnSaveTheBestForLast;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
