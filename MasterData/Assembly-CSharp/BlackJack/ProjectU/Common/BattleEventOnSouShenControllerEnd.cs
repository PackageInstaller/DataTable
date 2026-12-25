namespace BlackJack.ProjectU.Common;

public class BattleEventOnSouShenControllerEnd : BattleEvent
{
	public ControllerId ControllerId => (ControllerId)m_params[0];

	public BattleEventOnSouShenControllerEnd(ControllerId p1)
	{
		m_type = BattleEventType.BattleEventType_SouShen_OnControllerEnd;
		m_params[0] = p1;
	}
}
