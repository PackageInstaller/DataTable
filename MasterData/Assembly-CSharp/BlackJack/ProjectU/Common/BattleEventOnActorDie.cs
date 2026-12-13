namespace BlackJack.ProjectU.Common;

public class BattleEventOnActorDie : BattleEvent
{
	public BattleActorChar DeadActor => m_params[0] as BattleActorChar;

	public BattleActorChar AttackActor => m_params[1] as BattleActorChar;

	public DamageSourceInfo DamageSourceInfo => m_params[2] as DamageSourceInfo;

	public BattleEventOnActorDie(BattleActorChar _1, BattleActorChar _1, DamageSourceInfo _1)
	{
		m_type = BattleEventType.BattleEventType_OnActorDie;
		m_params[0] = _1;
		m_params[1] = _1;
		m_params[2] = _1;
	}
}
