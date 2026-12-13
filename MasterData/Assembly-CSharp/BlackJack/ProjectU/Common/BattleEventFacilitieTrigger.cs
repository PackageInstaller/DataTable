namespace BlackJack.ProjectU.Common;

public class BattleEventFacilitieTrigger : BattleEvent
{
	public int ActorId => (int)m_params[0];

	public int State => (int)m_params[1];

	public int CharacterId => (int)m_params[2];

	public BattleEventFacilitieTrigger(int _1, int _1, int _1)
	{
		m_type = BattleEventType.BattleEventType_FacilitieTrigger;
		m_params[0] = _1;
		m_params[1] = _1;
		m_params[2] = _1;
	}
}
