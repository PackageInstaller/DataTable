using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDamageStatAfterCastSkill : ActorBufTriggerable
{
	protected int m_count;

	protected ActorSkillBase m_activeSkill;

	protected ActorBufDamageStatAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024oFC()
	{
		m_count = 0;
		m_activeSkill = m_owner._0024OBC().ActiveSkill;
		if (m_activeSkill != null)
		{
			_0024PN();
		}
	}

	protected override bool _0024MFC()
	{
		return m_count > 0;
	}

	private void _0024PN()
	{
		AttackInfo attackInfo = m_activeSkill._0024tDA();
		switch (_0024QN())
		{
		case 1:
			m_count = _0024qN(attackInfo, DamageFlag.DamageFlag_Damage);
			break;
		case 2:
			m_count = _0024qN(attackInfo, DamageFlag.DamageFlag_Critical);
			break;
		case 3:
			m_count = _0024qN(attackInfo, DamageFlag.DamageFlag_Death);
			break;
		}
	}

	private int _0024qN(AttackInfo _1, DamageFlag _1)
	{
		int num = 0;
		foreach (AttackEffectInfo item in _1._0024UyA())
		{
			if (((uint)item.m_damageInfo.m_damageFlag & (uint)_1) == (uint)_1)
			{
				num++;
			}
		}
		return num;
	}

	private int _0024QN()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
