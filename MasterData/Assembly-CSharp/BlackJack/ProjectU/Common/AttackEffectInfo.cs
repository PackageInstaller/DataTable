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

	public AttackEffectInfo(BattleActorBase p1, DamageInfo p2, HealInfo p3)
	{
		m_destActor = p1;
		m_damageInfo = p2;
		m_healInfo = p3;
		m_dmgCount = 0;
	}

	public AttackEffectInfo _0024sYA()
	{
		DamageInfo p = ((m_damageInfo != null) ? m_damageInfo._0024DYA() : null);
		HealInfo p2 = ((m_healInfo != null) ? m_healInfo._0024EYA() : null);
		return new AttackEffectInfo(m_destActor, p, p2);
	}
}
