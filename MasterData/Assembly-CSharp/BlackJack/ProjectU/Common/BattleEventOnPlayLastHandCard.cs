namespace BlackJack.ProjectU.Common;

public class BattleEventOnPlayLastHandCard : BattleEvent
{
	public BattleSouShenCard Card => (BattleSouShenCard)m_params[0];

	public BattleEventOnPlayLastHandCard(BattleSouShenCard p1)
	{
		m_type = BattleEventType.BattleEventType_SouShen_OnPlayLastHandCard;
		m_params[0] = p1;
	}
}
