namespace BlackJack.ProjectU.Common;

public class BattleActorCompHpShield : BattleActorCompShieldBase
{
	public BattleActorCompHpShield(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override int _0024dfC()
	{
		return m_compShieldCommon._0024bkC();
	}

	public override int _0024efC(HealInfo _1)
	{
		_0024CBA();
		int shieldHeal = _1.m_shieldHeal;
		if (shieldHeal <= 0)
		{
			return m_curHp;
		}
		m_curHp += shieldHeal;
		_0024aBA();
		_0024fBA();
		return m_curHp;
	}

	public override void _0024UMC(DamageInfo _1)
	{
		if (m_curHp != 0)
		{
			_0024ABA(_1, _1.m_damage);
		}
	}
}
