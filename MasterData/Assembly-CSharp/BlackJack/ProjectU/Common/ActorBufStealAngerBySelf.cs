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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Ns(), _0024os(), _0024Os());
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
		int num = 0;
		int num2 = _0024ps();
		foreach (BattleActorBase item in _0024nFC())
		{
			foreach (ActorSkillBase item2 in item._0024JCC())
			{
				if (item2._0024EoC())
				{
					int num3 = item._0024CdC(item2._0024foC());
					item._0024DdC(item2._0024foC(), num2);
					int num4 = item._0024CdC(item2._0024foC());
					num += num3 - num4;
				}
			}
		}
		foreach (ActorSkillBase item3 in m_owner._0024JCC())
		{
			if (item3._0024EoC())
			{
				m_owner._0024ddC(item3._0024foC(), num);
			}
		}
	}

	protected int _0024Ns()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024os()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Os()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024ps()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
