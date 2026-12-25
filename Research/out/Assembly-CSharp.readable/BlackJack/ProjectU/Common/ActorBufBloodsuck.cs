using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufBloodsuck : ActorBufTriggerable
{
	public ActorBufBloodsuck(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		FightCtx fightCtx = m_owner._0024ghC();
		int num = 0;
		if (fightCtx.ActiveSkill._0024WtC() == m_owner && fightCtx.ActiveSkillAttackInfo != null)
		{
			foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024qYA())
			{
				if (item.m_damageInfo != null)
				{
					num += item.m_damageInfo.AllDamageOverFlow;
				}
			}
		}
		if (fightCtx.MapPassiveSkillAttackInfos.TryGetValue(m_owner._0024wgC(), out var value))
		{
			foreach (AttackEffectInfo item2 in value._0024qYA())
			{
				DamageInfo damageInfo = item2.m_damageInfo;
				if (damageInfo != null && damageInfo.m_srcActor == m_owner)
				{
					num += item2.m_damageInfo.AllDamageOverFlow;
				}
			}
		}
		Fix64 p = m_owner._0024LGC(PropertiesId.PropertiesId_HealAdd_F);
		Fix64 p2 = m_owner._0024LGC(PropertiesId.PropertiesId_BeHealSub_F);
		int num2 = (int)(long)Formula._0024WF((Fix64)num, (Fix64)_0024cL(), p, p2);
		HealInfo healInfo = new HealInfo();
		healInfo.m_showHeal = num2;
		healInfo.m_heal = num2;
		healInfo.m_isHealSelf = true;
		healInfo.m_destActor = m_owner;
		healInfo.m_srcActor = m_owner;
		m_owner._0024IHC(healInfo);
		ActorSkillNormalAttackBase._0024rhA(healInfo, DeadType.DeadType_Normal);
		if (healInfo.m_reverseHealInfo.Count > 0)
		{
			AttackInfo attackInfo = new AttackInfo();
			attackInfo.m_srcActor = m_owner;
			for (int i = 0; i < healInfo.m_reverseHealInfo.Count; i++)
			{
				attackInfo._0024PYA(m_owner, healInfo.m_reverseHealInfo.get_Item(i), null);
				m_owner._0024ghC()._0024LYA(healInfo.m_reverseHealInfo.get_Item(i));
			}
			m_owner._0024ghC()._0024IYA(attackInfo);
			m_owner._0024ghC()._0024MYA(attackInfo);
		}
	}

	protected int _0024cL()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
