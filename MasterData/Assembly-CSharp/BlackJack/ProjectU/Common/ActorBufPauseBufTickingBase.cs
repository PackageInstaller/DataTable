using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPauseBufTickingBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufPauseBufTickingBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		_0024uq();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected void _0024uq()
	{
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected int _0024Uq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024vq()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return -1;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Vq()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}
}
