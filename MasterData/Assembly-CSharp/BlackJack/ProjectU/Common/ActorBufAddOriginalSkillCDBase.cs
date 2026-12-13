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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024lJ(), _0024LJ(), _0024mJ());
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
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

	protected override void _0024LFC()
	{
		SkillGroup skillGroup = _0024MJ();
		int num = _0024nJ();
		int num2 = _0024NJ();
		foreach (BattleActorBase item in _0024nFC())
		{
			List<ActorSkillBase> list = new List<ActorSkillBase>();
			foreach (ActorSkillBase item2 in item._0024JCC())
			{
				if (item2._0024SCA(skillGroup))
				{
					list.Add(item2);
				}
			}
			if (num > 1 && list.Count > num)
			{
				list.Sort((ActorSkillBase actorSkillBase, ActorSkillBase actorSkillBase2) => actorSkillBase._0024AoC() - actorSkillBase2._0024AoC());
				list = list.GetRange(0, num);
			}
			foreach (ActorSkillBase item3 in list)
			{
				item3._0024ACA(num2);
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
