namespace BlackJack.ProjectU.Common;

public class BattleEventOnSouShenEndTurn : BattleEvent
{
	public ControllerId ControllerId => (ControllerId)m_params[0];

	public BattleEventOnSouShenEndTurn(ControllerId _1)
	{
		m_type = BattleEventType.BattleEventType_SouShen_EndTurn;
		m_params[0] = _1;
	}
}
