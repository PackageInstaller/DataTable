using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateGroundBufBySpecialActor : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufCreateGroundBufBySpecialActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024HM(), _0024hM());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		_0024GM();
	}

	protected override bool _0024MFC()
	{
		if (m_confInfo.GroundBufID > 0)
		{
			return true;
		}
		return _0024NFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		if (_0024al() != null)
		{
			this._0024pp(_0024iM(), _0024NFC(), _1: true);
		}
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected void _0024GM()
	{
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected int _0024hM()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024HM()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024iM()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
