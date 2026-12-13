namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorExtraActive : BattleEvent
{
	public int ActorId => (int)m_params[0];

	public BattleEventOnActorExtraActive(int _1)
	{
		m_type = BattleEventType.BattleEventType_OnActorExtraActive;
		m_params[0] = _1;
	}
}
