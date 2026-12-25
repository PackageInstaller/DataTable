namespace BlackJack.ProjectU.Common;

public class BattleEventAfterPlayCard : BattleEvent
{
	public ControllerId ControllerId => (ControllerId)m_params[0];

	public BattleSouShenCard Card => (BattleSouShenCard)m_params[1];

	public int Turn => (int)m_params[2];

	public int Cost => (int)m_params[3];

	public BattleEventAfterPlayCard(ControllerId p1, BattleSouShenCard p2, int p3, int p4)
	{
		m_type = BattleEventType.BattleEventType_SouShen_AfterPlayCard;
		m_params[0] = p1;
		m_params[1] = p2;
		m_params[2] = p3;
		m_params[3] = p4;
	}
}
