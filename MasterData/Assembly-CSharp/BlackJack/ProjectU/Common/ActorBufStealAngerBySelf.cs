using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufStealAngerBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufStealAngerBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024ns(), _0024Ns(), _0024os());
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
		int num = 0;
		int num2 = _0024Os();
		foreach (BattleActorBase item in _0024JkC())
		{
			foreach (ActorSkillBase item2 in item._0024fhC())
			{
				if (item2._0024BSC())
				{
					int num3 = item._0024yhC(item2._0024cSC());
					item._0024zhC(item2._0024cSC(), num2);
					int num4 = item._0024yhC(item2._0024cSC());
					num += num3 - num4;
				}
			}
		}
		foreach (ActorSkillBase item3 in m_owner._0024fhC())
		{
			if (item3._0024BSC())
			{
				m_owner._0024YhC(item3._0024cSC(), num);
			}
		}
	}

	protected int _0024ns()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Ns()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024os()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024Os()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
