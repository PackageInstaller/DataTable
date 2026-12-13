namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorOnCooperateAttack : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public CooperateAttackEventInfo AttackEventInfo => m_params[1] as CooperateAttackEventInfo;

	public BattleEventOnActorOnCooperateAttack(BattleActorChar _1, CooperateAttackEventInfo _1)
	{
		m_type = BattleEventType.BattleEventType_CooperateAttack;
		m_params[0] = _1;
		m_params[1] = _1;
	}
}
