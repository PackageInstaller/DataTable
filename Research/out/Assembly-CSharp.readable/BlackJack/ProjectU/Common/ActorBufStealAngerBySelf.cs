using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufStealAngerBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufStealAngerBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024os(), _0024Os(), _0024ps());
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
		int num = 0;
		int p = _0024Ps();
		foreach (BattleActorBase item in _0024hlC())
		{
			foreach (ActorSkillBase item2 in item._0024biC())
			{
				if (item2._0024aTC())
				{
					int num2 = item._0024uiC(item2._0024ATC());
					item._0024viC(item2._0024ATC(), p);
					int num3 = item._0024uiC(item2._0024ATC());
					num += num2 - num3;
				}
			}
		}
		foreach (ActorSkillBase item3 in m_owner._0024biC())
		{
			if (item3._0024aTC())
			{
				m_owner._0024UiC(item3._0024ATC(), num);
			}
		}
	}

	protected int _0024os()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Os()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024ps()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024Ps()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
