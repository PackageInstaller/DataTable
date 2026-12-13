using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDepriveSummonBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufDepriveSummonBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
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
		int num2 = _0024ao();
		BattleTeamBase battleTeamBase = m_owner._0024KbC();
		foreach (BattleActorBase item in _0024nFC())
		{
			if (item.MasterID > 0)
			{
				item._0024zi(m_owner);
				item._0024ii(battleTeamBase);
				item._0024iAb(item);
				num++;
				if (num2 > 0)
				{
					ActorBufTriggerHelper._0024yu(item, num2, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
				}
			}
		}
		if (num > 0)
		{
			num2 = _0024Ao();
			if (num2 > 0)
			{
				ActorBufTriggerHelper._0024yu(m_owner, num2, num, -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024YN(), _0024zN(), _0024ZN());
	}

	private int _0024YN()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024zN()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024ZN()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024ao()
	{
		if (m_confInfo.FuncParams.Count > 3)
		{
			return m_confInfo.FuncParams.get_Item(3);
		}
		return 0;
	}

	private int _0024Ao()
	{
		if (m_confInfo.FuncParams.Count > 4)
		{
			return m_confInfo.FuncParams.get_Item(4);
		}
		return 0;
	}
}
