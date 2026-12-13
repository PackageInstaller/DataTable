using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class ActorBufBloodsuckBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufBloodsuckBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override bool _0024UFC()
	{
		if (m_owner._0024OBC().ActiveSkillAttackInfo == null)
		{
			return false;
		}
		return base._0024UFC();
	}

	protected override void _0024LFC()
	{
		FightCtx fightCtx = m_owner._0024OBC();
		if (fightCtx.ActiveSkillAttackInfo == null)
		{
			return;
		}
		int num = 0;
		foreach (AttackEffectInfo item in fightCtx.ActiveSkillAttackInfo._0024UyA())
		{
			if (item.m_damageInfo != null)
			{
				num += item.m_damageInfo.AllDamageOverFlow;
			}
		}
		foreach (BattleActorBase item2 in _0024nFC())
		{
			Fix64 fix = item2._0024ubC(PropertiesId.PropertiesId_HealAdd_F);
			Fix64 fix2 = item2._0024ubC(PropertiesId.PropertiesId_BeHealSub_F);
			int num2 = (int)(long)Formula._0024wF((Fix64)num, (Fix64)_0024eL(), fix, fix2);
			HealInfo healInfo = new HealInfo();
			healInfo.m_showHeal = num2;
			healInfo.m_heal = num2;
			healInfo.m_isHealSelf = true;
			healInfo.m_destActor = item2 as BattleActorChar;
			healInfo.m_srcActor = m_owner;
			item2._0024rcC(healInfo);
			ActorSkillNormalAttackBase._0024FhA(healInfo, DeadType.DeadType_Normal);
			if (healInfo.m_reverseHealInfo.Count > 0)
			{
				AttackInfo attackInfo = new AttackInfo();
				attackInfo.m_srcActor = m_owner;
				for (int i = 0; i < healInfo.m_reverseHealInfo.Count; i++)
				{
					attackInfo._0024uyA(item2, healInfo.m_reverseHealInfo.get_Item(i), null);
					m_owner._0024OBC()._0024qyA(healInfo.m_reverseHealInfo.get_Item(i));
				}
				m_owner._0024OBC()._0024nyA(attackInfo);
				m_owner._0024OBC()._0024ryA(attackInfo);
			}
		}
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024CL(), _0024dL(), _0024DL());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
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
