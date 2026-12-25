using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufPauseBufTickingBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufPauseBufTickingBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024Uq();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	protected override void _0024FlC()
	{
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected void _0024Uq()
	{
		m_bufEffectTargetsCollector._0024smC();
	}

	protected int _0024vq()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Vq()
	{
		if (m_confInfo.FuncParams.Count <= 1)
		{
			return -1;
		}
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024wq()
	{
		if (m_confInfo.FuncParams.Count <= 2)
		{
			return 1;
		}
		return m_confInfo.FuncParams.get_Item(2);
	}
}
