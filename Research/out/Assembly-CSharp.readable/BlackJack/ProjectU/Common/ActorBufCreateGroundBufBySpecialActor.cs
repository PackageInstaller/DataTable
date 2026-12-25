using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufCreateGroundBufBySpecialActor : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufCreateGroundBufBySpecialActor(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024HM(), _0024hM());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024GM();
	}

	protected override bool _0024GlC()
	{
		if (m_confInfo.GroundBufID > 0)
		{
			return true;
		}
		return _0024HlC().Count > 0;
	}

	protected override void _0024FlC()
	{
		if (_0024al() != null)
		{
			this._0024pp(_0024iM(), _0024HlC(), p4: true);
		}
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected void _0024GM()
	{
		m_bufEffectTargetsCollector._0024smC();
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
