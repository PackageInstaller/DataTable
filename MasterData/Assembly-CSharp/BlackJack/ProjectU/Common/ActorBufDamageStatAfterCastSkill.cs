using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDamageStatAfterCastSkill : ActorBufTriggerable
{
	protected int m_count;

	protected ActorSkillBase m_activeSkill;

	protected ActorBufDamageStatAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024ilC()
	{
		m_count = 0;
		m_activeSkill = m_owner._0024ghC().ActiveSkill;
		if (m_activeSkill != null)
		{
			_0024PN();
		}
	}

	protected override bool _0024GlC()
	{
		return m_count > 0;
	}

	private void _0024PN()
	{
		AttackInfo p = m_activeSkill._0024VDA();
		switch (_0024QN())
		{
		case 1:
			m_count = _0024qN(p, DamageFlag.DamageFlag_Damage);
			break;
		case 2:
			m_count = _0024qN(p, DamageFlag.DamageFlag_Critical);
			break;
		case 3:
			m_count = _0024qN(p, DamageFlag.DamageFlag_Death);
			break;
		}
	}

	private int _0024qN(AttackInfo p1, DamageFlag p2)
	{
		int num = 0;
		foreach (AttackEffectInfo item in p1._0024qYA())
		{
			if (((uint)item.m_damageInfo.m_damageFlag & (uint)p2) == (uint)p2)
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
