using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSpecialShield : BattleActorCompShieldBase
{
	public BattleActorCompSpecialShield(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public override int _0024xkC()
	{
		return m_shieldConfInfo.HpMax;
	}

	public override int _0024ykC(HealInfo p1)
	{
		p1.m_shieldHeal = 0;
		p1.m_showShieldHeal = 0;
		return 0;
	}

	public override void _0024PsC(DamageInfo p1)
	{
		if (m_curHp != 0)
		{
			if (_0024IBA(p1))
			{
				p1.m_damage = 0;
				p1.m_shieldDamage = 0;
				p1.m_showDamage = 0;
				p1.m_damageFlag |= 4;
			}
			else
			{
				_0024dBA(p1, p1.m_showDamage = Math.Min(p1.m_damage, m_shieldConfInfo.FixedDamage));
			}
		}
	}

	public override void _0024qsC(DamageInfo p1)
	{
		if (_0024IBA(p1))
		{
			p1.m_damage = 0;
		}
		else
		{
			p1.m_damage = Math.Min(p1.m_damage, m_shieldConfInfo.FixedDamage);
		}
	}

	public override void _0024QsC(bool p1, int p2)
	{
		if (p1)
		{
			m_curHp += p2;
			_0024CBA();
		}
		else
		{
			m_curHp -= p2;
			if (m_curHp < 0)
			{
				m_curHp = 0;
			}
		}
		if (_0024ukC())
		{
			_0024GBA(p1: false);
		}
		else
		{
			_0024HBA();
		}
	}

	private bool _0024IBA(DamageInfo p1)
	{
		if ((p1.m_damageFlag & 4) != 0)
		{
			return true;
		}
		if (m_shieldConfInfo.ImmuneBufDamage == 1 && !p1.m_isFromActiveSkill)
		{
			return true;
		}
		if (m_shieldConfInfo.ImmuneAbsoluteDamage == 1 && p1.m_damgeType == DamageInfo.DamageType.Absolute)
		{
			FightCtx fightCtx = m_env._0024Wed();
			if (fightCtx.CurrentContextSkill is ActorSkillNormalAttackBase actorSkillNormalAttackBase && actorSkillNormalAttackBase._0024mvC() == SkillDamageType.SkillDamageType_SpecialAbsolute)
			{
				return false;
			}
			ActorBufBase currentContextBuf = fightCtx.CurrentContextBuf;
			if (currentContextBuf != null && currentContextBuf._0024VK() == BufFuncType.BufFuncType_DamageBySelfByStoreValueBuffPercentImm)
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
