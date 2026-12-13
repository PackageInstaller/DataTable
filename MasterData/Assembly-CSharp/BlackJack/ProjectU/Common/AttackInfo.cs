using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class AttackInfo
{
	public BattleActorBase m_srcActor;

	public ActorSkillBase m_srcSkill;

	private readonly List<AttackEffectInfo> _0024Vv = new List<AttackEffectInfo>();

	public void _0024uyA(BattleActorBase _1, DamageInfo _1, HealInfo _1)
	{
		_0024Vv.Add(new AttackEffectInfo
		{
			m_destActor = _1,
			m_damageInfo = _1,
			m_healInfo = _1
		});
		if (_1 != null)
		{
			for (int i = 0; i < _1.m_reverseHealInfo.Count; i++)
			{
				_0024Vv.Add(new AttackEffectInfo
				{
					m_destActor = _1,
					m_damageInfo = _1.m_reverseHealInfo.get_Item(i),
					m_healInfo = null
				});
			}
		}
		if (_1 == null)
		{
			return;
		}
		foreach (HealInfo item in _1.m_reverseDamageInfo)
		{
			_0024Vv.Add(new AttackEffectInfo
			{
				m_destActor = _1,
				m_damageInfo = null,
				m_healInfo = item
			});
		}
	}

	public IEnumerable<AttackEffectInfo> _0024UyA()
	{
		return _0024Vv;
	}

	public AttackEffectInfo _0024vyA(BattleActorBase _1)
	{
		return _0024Vv.Find((AttackEffectInfo attackEffectInfo) => attackEffectInfo.m_destActor == _1);
	}

	public void _0024VyA(AttackInfo _1)
	{
		foreach (AttackEffectInfo item in _1._0024Vv)
		{
			AttackEffectInfo attackEffectInfo = _0024vyA(item.m_destActor);
			if (attackEffectInfo == null)
			{
				AttackEffectInfo attackEffectInfo2 = item._0024WyA();
				if (attackEffectInfo2.m_damageInfo != null && attackEffectInfo2.m_damageInfo.AllDamage > 0)
				{
					attackEffectInfo2.m_dmgCount = 1;
				}
				_0024Vv.Add(attackEffectInfo2);
				continue;
			}
			AttackEffectInfo attackEffectInfo3 = item;
			if (attackEffectInfo3.m_damageInfo != null && attackEffectInfo3.m_damageInfo.AllDamage > 0)
			{
				attackEffectInfo.m_dmgCount++;
			}
			if (attackEffectInfo.m_damageInfo != null && attackEffectInfo3.m_damageInfo != null)
			{
				attackEffectInfo.m_damageInfo.m_damage += attackEffectInfo3.m_damageInfo.m_damage;
				attackEffectInfo.m_damageInfo.m_showDamage += attackEffectInfo3.m_damageInfo.m_showDamage;
				attackEffectInfo.m_damageInfo.m_shieldDamage += attackEffectInfo3.m_damageInfo.m_shieldDamage;
				attackEffectInfo.m_damageInfo.m_damageFlag |= attackEffectInfo3.m_damageInfo.m_damageFlag;
				attackEffectInfo.m_damageInfo.m_isFromActiveSkill |= attackEffectInfo3.m_damageInfo.m_isFromActiveSkill;
				attackEffectInfo.m_damageInfo.m_isFromGuardAttack |= attackEffectInfo3.m_damageInfo.m_isFromGuardAttack;
			}
			else if (attackEffectInfo.m_damageInfo == null && attackEffectInfo3.m_damageInfo != null)
			{
				attackEffectInfo.m_damageInfo = attackEffectInfo3.m_damageInfo;
			}
			if (attackEffectInfo.m_healInfo != null && attackEffectInfo3.m_healInfo != null)
			{
				attackEffectInfo.m_healInfo.m_heal += attackEffectInfo3.m_healInfo.m_heal;
				attackEffectInfo.m_healInfo.m_shieldHeal += attackEffectInfo3.m_healInfo.m_shieldHeal;
				attackEffectInfo.m_healInfo.m_flag |= attackEffectInfo3.m_healInfo.m_flag;
				attackEffectInfo.m_healInfo.m_isFromActiveSkill |= attackEffectInfo3.m_healInfo.m_isFromActiveSkill;
			}
			else if (attackEffectInfo.m_healInfo == null && attackEffectInfo3.m_healInfo != null)
			{
				attackEffectInfo.m_healInfo = attackEffectInfo3.m_healInfo;
			}
		}
	}
}
