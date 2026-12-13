using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateGroundBufBySelf : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufCreateGroundBufBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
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

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected override void _0024LFC()
	{
		if (_0024al() != null)
		{
			this._0024Op(_0024FM(), _0024NFC(), _0024fM(), _0024fM());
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
