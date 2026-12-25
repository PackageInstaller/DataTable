namespace BlackJack.ProjectU.Common;

public class BattleEventOnSouShenMilling : BattleEvent
{
	public ControllerId ControllerId => (ControllerId)m_params[0];

	public BattleEventOnSouShenMilling(ControllerId p1)
	{
		m_type = BattleEventType.BattleEventType_SouShen_Milling;
		m_params[0] = p1;
	}
}
