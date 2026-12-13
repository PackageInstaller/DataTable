namespace BlackJack.ProjectU.Common;

public class BattleEventAfterPlayCard : BattleEvent
{
	public ControllerId ControllerId => (ControllerId)m_params[0];

	public BattleSouShenCard Card => (BattleSouShenCard)m_params[1];

	public int Turn => (int)m_params[2];

	public int Cost => (int)m_params[3];

	public BattleEventAfterPlayCard(ControllerId _1, BattleSouShenCard _1, int _1, int _1)
	{
		m_type = BattleEventType.BattleEventType_SouShen_AfterPlayCard;
		m_params[0] = _1;
		m_params[1] = _1;
		m_params[2] = _1;
		m_params[3] = _1;
	}
}
