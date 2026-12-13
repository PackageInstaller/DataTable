namespace BlackJack.ProjectU.Common;

public class BattleEventGetHandCard : BattleEvent
{
	public ControllerId ControllerId => (ControllerId)m_params[0];

	public BattleSouShenCard Card => (BattleSouShenCard)m_params[1];

	public BattleEventGetHandCard(ControllerId _1, BattleSouShenCard _1)
	{
		m_type = BattleEventType.BattleEventType_SouShen_GetHandCard;
		m_params[0] = _1;
		m_params[1] = _1;
	}
}
