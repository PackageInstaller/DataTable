using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufAddOriginalSkillCDBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufAddOriginalSkillCDBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024lJ(), _0024LJ(), _0024mJ());
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		SkillGroup skillGroup = _0024MJ();
		int num = _0024nJ();
		int num2 = _0024NJ();
		foreach (BattleActorBase item in _0024JkC())
		{
			List<ActorSkillBase> list = new List<ActorSkillBase>();
			foreach (ActorSkillBase item2 in item._0024fhC())
			{
				if (item2._0024qCA(skillGroup))
				{
					list.Add(item2);
				}
			}
			if (num > 1 && list.Count > num)
			{
				list.Sort((ActorSkillBase actorSkillBase, ActorSkillBase actorSkillBase2) => actorSkillBase._0024XsC() - actorSkillBase2._0024XsC());
				list = list.GetRange(0, num);
			}
			foreach (ActorSkillBase item3 in list)
			{
				item3._0024ycA(num2);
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
