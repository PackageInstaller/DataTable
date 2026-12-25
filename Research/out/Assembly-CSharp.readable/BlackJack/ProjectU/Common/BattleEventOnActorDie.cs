namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorDie : BattleEvent
{
	public BattleActorChar DeadActor => m_params[0] as BattleActorChar;

	public BattleActorChar AttackActor => m_params[1] as BattleActorChar;

	public DamageSourceInfo DamageSourceInfo => m_params[2] as DamageSourceInfo;

	public BattleEventOnActorDie(BattleActorChar p1, BattleActorChar p2, DamageSourceInfo p3)
	{
		m_type = BattleEventType.BattleEventType_OnActorDie;
		m_params[0] = p1;
		m_params[1] = p2;
		m_params[2] = p3;
	}
}
