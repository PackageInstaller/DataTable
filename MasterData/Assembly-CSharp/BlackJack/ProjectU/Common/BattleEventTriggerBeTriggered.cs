namespace BlackJack.ProjectU.Common;

public class BattleEventTriggerBeTriggered : BattleEvent
{
	public int TriggerId => (int)m_params[0];

	public BattleEventTriggerBeTriggered(int _1)
	{
		m_type = BattleEventType.BattleEventType_TriggerBeTriggered;
		m_params[0] = _1;
	}
}
