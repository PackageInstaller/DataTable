namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorOnCooperateDefend : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public CooperateDefendEventInfo DefendEventInfo => m_params[1] as CooperateDefendEventInfo;

	public BattleEventOnActorOnCooperateDefend(BattleActorChar _1, CooperateDefendEventInfo _1)
	{
		m_type = BattleEventType.BattleEventType_CooperateDefend;
		m_params[0] = _1;
		m_params[1] = _1;
	}
}
