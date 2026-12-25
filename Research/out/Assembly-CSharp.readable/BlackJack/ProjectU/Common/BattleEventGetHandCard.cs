namespace BlackJack.ProjectU.Common;

public class BattleEventGetHandCard : BattleEvent
{
	public ControllerId ControllerId => (ControllerId)m_params[0];

	public BattleSouShenCard Card => (BattleSouShenCard)m_params[1];

	public BattleEventGetHandCard(ControllerId p1, BattleSouShenCard p2)
	{
		m_type = BattleEventType.BattleEventType_SouShen_GetHandCard;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
