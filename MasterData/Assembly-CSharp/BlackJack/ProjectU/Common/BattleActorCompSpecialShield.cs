using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompSpecialShield : BattleActorCompShieldBase
{
	public BattleActorCompSpecialShield(IBattleActorCompOwner _1)
		: base(_1)
	{
	}

	public override int _0024dfC()
	{
		return m_shieldConfInfo.HpMax;
	}

	public override int _0024efC(HealInfo _1)
	{
		_1.m_shieldHeal = 0;
		_1.m_showShieldHeal = 0;
		return 0;
	}

	public override void _0024UMC(DamageInfo _1)
	{
		if (m_curHp != 0)
		{
			if (_0024gBA(_1))
			{
				_1.m_damage = 0;
				_1.m_shieldDamage = 0;
				_1.m_showDamage = 0;
				_1.m_damageFlag |= 4;
			}
			else
			{
				_0024ABA(_1, _1.m_showDamage = Math.Min(_1.m_damage, m_shieldConfInfo.FixedDamage));
			}
		}
	}

	public override void _0024vMC(DamageInfo _1)
	{
		if (_0024gBA(_1))
		{
			_1.m_damage = 0;
		}
		else
		{
			_1.m_damage = Math.Min(_1.m_damage, m_shieldConfInfo.FixedDamage);
		}
	}

	public override void _0024VMC(bool _1, int _1)
	{
		if (_1)
		{
			m_curHp += _1;
			_0024aBA();
		}
		else
		{
			m_curHp -= _1;
			if (m_curHp < 0)
			{
				m_curHp = 0;
			}
		}
		if (_0024afC())
		{
			_0024eBA(false);
		}
		else
		{
			_0024fBA();
		}
	}

	private bool _0024gBA(DamageInfo _1)
	{
		if ((_1.m_damageFlag & 4) != 0)
		{
			return true;
		}
		if (m_shieldConfInfo.ImmuneBufDamage == 1 && !_1.m_isFromActiveSkill)
		{
			return true;
		}
		if (m_shieldConfInfo.ImmuneAbsoluteDamage == 1 && _1.m_damgeType == DamageInfo.DamageType.Absolute)
		{
			FightCtx fightCtx = m_env._0024SYC();
			if (fightCtx.CurrentContextSkill is ActorSkillNormalAttackBase actorSkillNormalAttackBase && actorSkillNormalAttackBase._0024oPC() == SkillDamageType.SkillDamageType_SpecialAbsolute)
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
