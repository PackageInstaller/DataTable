namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorTeleportBySkill : BattleEvent
{
	public int ActorId => (int)m_params[0];

	public BattleEventOnActorTeleportBySkill(int _1)
	{
		m_type = BattleEventType.BattleEventType_OnActorTeleportBySkill;
		m_params[0] = _1;
	}
}
