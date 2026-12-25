namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorOnCooperateDefend : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public CooperateDefendEventInfo DefendEventInfo => m_params[1] as CooperateDefendEventInfo;

	public BattleEventOnActorOnCooperateDefend(BattleActorChar p1, CooperateDefendEventInfo p2)
	{
		m_type = BattleEventType.BattleEventType_CooperateDefend;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
