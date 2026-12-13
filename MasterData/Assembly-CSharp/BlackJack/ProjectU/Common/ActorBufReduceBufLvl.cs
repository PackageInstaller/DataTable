using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReduceBufLvl : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufReduceBufLvl(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		base._0024lFC();
		if (_0024YQ() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024zQ(), _0024ZQ());
		}
	}

	private int _0024YQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024zQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024ZQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024ar()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024Ar()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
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
		foreach (BattleActorBase item in _0024nFC())
		{
			ActorBufBase actorBufBase = item._0024QBC(_0024ar());
			if (actorBufBase != null)
			{
				item._0024KcC(actorBufBase, _0024Ar());
			}
		}
	}
}
