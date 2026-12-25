namespace BlackJack.ProjectU.Common;

public class BattleActorCompHpShield : BattleActorCompShieldBase
{
	public BattleActorCompHpShield(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override int _0024xkC()
	{
		return m_compShieldCommon._0024wpC();
	}

	public override int _0024ykC(HealInfo p1)
	{
		_0024fBA();
		int shieldHeal = p1.m_shieldHeal;
		if (shieldHeal <= 0)
		{
			return m_curHp;
		}
		m_curHp += shieldHeal;
		_0024CBA();
		_0024HBA();
		return m_curHp;
	}

	public override void _0024PsC(DamageInfo p1)
	{
		if (m_curHp != 0)
		{
			_0024dBA(p1, p1.m_damage);
		}
	}
}
