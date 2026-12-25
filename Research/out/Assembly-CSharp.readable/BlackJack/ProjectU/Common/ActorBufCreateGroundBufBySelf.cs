using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateGroundBufBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufCreateGroundBufBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		if (_0024gM())
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelfOnlyGrids(this, _0024EM());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024EM());
		}
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected override void _0024FlC()
	{
		if (_0024al() != null)
		{
			this._0024Op(_0024FM(), _0024HlC(), _0024fM(), _0024fM());
		}
	}

	protected int _0024EM()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected bool _0024fM()
	{
		return m_confInfo.FuncParams.get_Item(1) == 1;
	}

	protected int _0024FM()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected bool _0024gM()
	{
		if (m_confInfo.FuncParams.Count > 3)
		{
			return m_confInfo.FuncParams.get_Item(3) > 0;
		}
		return false;
	}
}
