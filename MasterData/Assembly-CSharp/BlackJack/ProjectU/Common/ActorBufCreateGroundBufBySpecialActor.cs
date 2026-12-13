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

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024HM(), _0024hM());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		_0024GM();
	}

	protected override bool _0024jkC()
	{
		if (m_confInfo.GroundBufID > 0)
		{
			return true;
		}
		return _0024kkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		if (_0024al() != null)
		{
			this._0024pp(_0024iM(), _0024kkC(), _1: true);
		}
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected void _0024GM()
	{
		m_bufEffectTargetsCollector._0024UlC();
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
