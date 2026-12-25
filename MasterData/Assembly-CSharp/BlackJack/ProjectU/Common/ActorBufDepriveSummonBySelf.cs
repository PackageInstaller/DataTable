using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDepriveSummonBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufDepriveSummonBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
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
		int num2 = _0024ao();
		BattleTeamBase p = m_owner._0024cGC();
		foreach (BattleActorBase item in _0024hlC())
		{
			if (item.MasterID > 0)
			{
				item._0024zi(m_owner);
				item._0024ii(p);
				item._0024Obb(item);
				num++;
				if (num2 > 0)
				{
					ActorBufTriggerHelper._0024zu(item, num2, 1, -1, BufSrcType.BuffApply, m_owner, null, this);
				}
			}
		}
		if (num > 0)
		{
			num2 = _0024Ao();
			if (num2 > 0)
			{
				ActorBufTriggerHelper._0024zu(m_owner, num2, num, -1, BufSrcType.BuffApply, m_owner, null, this);
			}
		}
	}

	protected override void _0024flC()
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
