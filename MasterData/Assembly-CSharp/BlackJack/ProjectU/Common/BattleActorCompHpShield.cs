namespace BlackJack.ProjectU.Common;

public class BattleActorCompHpShield : BattleActorCompShieldBase
{
	public BattleActorCompHpShield(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override int _0024zjC()
	{
		return m_compShieldCommon._0024XoC();
	}

	public override int _0024aJC(HealInfo _1)
	{
		_0024bBA();
		int shieldHeal = _1.m_shieldHeal;
		if (shieldHeal <= 0)
		{
			return m_curHp;
		}
		m_curHp += shieldHeal;
		_0024YbA();
		_0024DBA();
		return m_curHp;
	}

	public override void _0024rrC(DamageInfo _1)
	{
		if (m_curHp != 0)
		{
			_0024zbA(_1, _1.m_damage);
		}
	}
}
