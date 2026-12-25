namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorAttackTarget : BattleEvent
{
	public BattleActorChar SrcActor => m_params[0] as BattleActorChar;

	public BattleActorChar DestActor => m_params[1] as BattleActorChar;

	public BattleEventOnActorAttackTarget(BattleActorChar p1, BattleActorChar p2)
	{
		m_type = BattleEventType.BattleEventType_OnActorAttackTarget;
		m_params[0] = p1;
		m_params[1] = p2;
	}
}
