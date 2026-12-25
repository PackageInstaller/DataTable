namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorActionEnd : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public BattleEventOnActorActionEnd(BattleActorChar p1)
	{
		m_type = BattleEventType.BattleEventType_OnActorActionEnd;
		m_params[0] = p1;
	}
}
