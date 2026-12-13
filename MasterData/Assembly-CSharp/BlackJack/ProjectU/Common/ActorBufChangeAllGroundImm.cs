using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeAllGroundImm : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufChangeAllGroundImm(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelfOnlyGroundBuf(this, _0024em(), _0024Em());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		_0024Dm();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected void _0024Dm()
	{
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override void _0024ikC()
	{
		this._0024pp(_0024fm(), _0024kkC(), _1: false);
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	private int _0024em()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Em()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024fm()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
