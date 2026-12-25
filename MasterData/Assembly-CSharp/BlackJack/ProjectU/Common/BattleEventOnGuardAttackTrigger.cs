namespace BlackJack.ProjectU.Common;

public class BattleEventOnGuardAttackTrigger : BattleEvent
{
	public BattleActorChar Actor => m_params[0] as BattleActorChar;

	public BattleEventOnGuardAttackTrigger(BattleActorChar p1)
	{
		m_type = BattleEventType.BattleEventType_OnGuardAttackTrigger;
		m_params[0] = p1;
	}
}
