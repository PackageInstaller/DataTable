using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufBloodsuck : ActorBufTriggerable
{
	public ActorBufBloodsuck(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		FightCtx fightCtx = m_owner._0024kgC();
		int num = 0;
		if (fightCtx.ActiveSkill._0024ysC() == m_owner && fightCtx.ActiveSkillAttackInfo != null)
		{
			foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024wyA())
			{
				if (item.m_damageInfo != null)
				{
					num += item.m_damageInfo.AllDamageOverFlow;
				}
			}
		}
		if (fightCtx.MapPassiveSkillAttackInfos.TryGetValue(m_owner._0024AFC(), out var value))
		{
			foreach (AttackEffectInfo item2 in value._0024wyA())
			{
				DamageInfo damageInfo = item2.m_damageInfo;
				if (damageInfo != null && damageInfo.m_srcActor == m_owner)
				{
					num += item2.m_damageInfo.AllDamageOverFlow;
				}
			}
		}
		Fix64 fix = m_owner._0024qFC(PropertiesId.PropertiesId_HealAdd_F);
		Fix64 fix2 = m_owner._0024qFC(PropertiesId.PropertiesId_BeHealSub_F);
		int num2 = (int)(long)Formula._0024WF((Fix64)num, (Fix64)_0024cL(), fix, fix2);
		HealInfo healInfo = new HealInfo();
		healInfo.m_showHeal = num2;
		healInfo.m_heal = num2;
		healInfo.m_isHealSelf = true;
		healInfo.m_destActor = m_owner;
		healInfo.m_srcActor = m_owner;
		m_owner._0024MGC(healInfo);
		ActorSkillNormalAttackBase._0024ChA(healInfo, DeadType.DeadType_Normal);
		if (healInfo.m_reverseHealInfo.Count > 0)
		{
			AttackInfo attackInfo = new AttackInfo();
			attackInfo.m_srcActor = m_owner;
			for (int i = 0; i < healInfo.m_reverseHealInfo.Count; i++)
			{
				attackInfo._0024VyA(m_owner, healInfo.m_reverseHealInfo.get_Item(i), null);
				m_owner._0024kgC()._0024RyA(healInfo.m_reverseHealInfo.get_Item(i));
			}
			m_owner._0024kgC()._0024OyA(attackInfo);
			m_owner._0024kgC()._0024SyA(attackInfo);
		}
	}

	protected int _0024cL()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
