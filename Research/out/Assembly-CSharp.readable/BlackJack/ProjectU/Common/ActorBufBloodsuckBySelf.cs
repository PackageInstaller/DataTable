using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufBloodsuckBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufBloodsuckBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override bool _0024OlC()
	{
		if (m_owner._0024ghC().ActiveSkillAttackInfo == null)
		{
			return false;
		}
		return base._0024OlC();
	}

	protected override void _0024FlC()
	{
		FightCtx fightCtx = m_owner._0024ghC();
		if (fightCtx.ActiveSkillAttackInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024qYA())
		{
			if (item.m_damageInfo != null)
			{
				num += item.m_damageInfo.AllDamageOverFlow;
			}
		}
		foreach (BattleActorBase item2 in _0024hlC())
		{
			Fix64 p = item2._0024LGC(PropertiesId.PropertiesId_HealAdd_F);
			Fix64 p2 = item2._0024LGC(PropertiesId.PropertiesId_BeHealSub_F);
			int num2 = (int)(long)Formula._0024WF((Fix64)num, (Fix64)_0024eL(), p, p2);
			HealInfo healInfo = new HealInfo();
			healInfo.m_showHeal = num2;
			healInfo.m_heal = num2;
			healInfo.m_isHealSelf = true;
			healInfo.m_destActor = item2 as BattleActorChar;
			healInfo.m_srcActor = m_owner;
			item2._0024IHC(healInfo);
			ActorSkillNormalAttackBase._0024rhA(healInfo, DeadType.DeadType_Normal);
			if (healInfo.m_reverseHealInfo.Count > 0)
			{
				AttackInfo attackInfo = new AttackInfo();
				attackInfo.m_srcActor = m_owner;
				for (int i = 0; i < healInfo.m_reverseHealInfo.Count; i++)
				{
					attackInfo._0024PYA(item2, healInfo.m_reverseHealInfo.get_Item(i), null);
					m_owner._0024ghC()._0024LYA(healInfo.m_reverseHealInfo.get_Item(i));
				}
				m_owner._0024ghC()._0024IYA(attackInfo);
				m_owner._0024ghC()._0024MYA(attackInfo);
			}
		}
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024CL(), _0024dL(), _0024DL());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	private int _0024CL()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024dL()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024DL()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024eL()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
