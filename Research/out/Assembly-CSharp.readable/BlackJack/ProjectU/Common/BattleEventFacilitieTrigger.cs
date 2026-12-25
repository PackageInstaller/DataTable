namespace BlackJack.ProjectU.Common;

public class BattleEventFacilitieTrigger : BattleEvent
{
	public int ActorId => (int)m_params[0];

	public int State => (int)m_params[1];

	public int CharacterId => (int)m_params[2];

	public BattleEventFacilitieTrigger(int p1, int p2, int p3)
	{
		m_type = BattleEventType.BattleEventType_FacilitieTrigger;
		m_params[0] = p2;
		m_params[1] = p3;
		m_params[2] = p1;
	}
}
