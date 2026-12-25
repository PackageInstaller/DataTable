using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAddOriginalSkillCDBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufAddOriginalSkillCDBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024lJ(), _0024LJ(), _0024mJ());
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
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

	protected override void _0024FlC()
	{
		SkillGroup p = _0024MJ();
		int num = _0024nJ();
		int p2 = _0024NJ();
		foreach (BattleActorBase item in _0024hlC())
		{
			List<ActorSkillBase> list = new List<ActorSkillBase>();
			foreach (ActorSkillBase item2 in item._0024biC())
			{
				if (item2._0024vCA(p))
				{
					list.Add(item2);
				}
			}
			if (num > 1 && list.Count > num)
			{
				list.Sort((ActorSkillBase actorSkillBase, ActorSkillBase actorSkillBase2) => actorSkillBase._0024wtC() - actorSkillBase2._0024wtC());
				list = list.GetRange(0, num);
			}
			foreach (ActorSkillBase item3 in list)
			{
				item3._0024dCA(p2);
			}
		}
		throw new NotImplementedException();
	}

	protected int _0024lJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024LJ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024mJ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected SkillGroup _0024MJ()
	{
		return (SkillGroup)m_confInfo.FuncParams.get_Item(3);
	}

	protected int _0024nJ()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024NJ()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
