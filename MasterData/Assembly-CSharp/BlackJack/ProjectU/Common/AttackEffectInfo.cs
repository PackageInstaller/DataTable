namespace BlackJack.ProjectU.Common;

public class AttackEffectInfo
{
	public BattleActorBase m_destActor;

	public DamageInfo m_damageInfo;

	public HealInfo m_healInfo;

	public int m_dmgCount;

	public AttackEffectInfo()
	{
	}

	public AttackEffectInfo(BattleActorBase _1, DamageInfo _1, HealInfo _1)
	{
		m_destActor = _1;
		m_damageInfo = _1;
		m_healInfo = _1;
		m_dmgCount = 0;
	}

	public AttackEffectInfo _0024WyA()
	{
		DamageInfo damageInfo = ((m_damageInfo != null) ? m_damageInfo._0024iyA() : null);
		HealInfo healInfo = ((m_healInfo != null) ? m_healInfo._0024jyA() : null);
		return new AttackEffectInfo(m_destActor, damageInfo, healInfo);
	}
}
