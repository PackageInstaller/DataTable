namespace BlackJack.ProjectU.Common;

public class BattleEventActorShareHp : BattleEvent
{
	public DamageInfo DamageInfo => m_params[0] as DamageInfo;

	public HealInfo HealInfo => m_params[1] as HealInfo;

	public BattleEventActorShareHp(DamageInfo _1, HealInfo _1)
	{
		m_type = BattleEventType.BattleEventType_ActorShareHp;
		m_params[0] = _1;
		m_params[1] = _1;
	}
}
