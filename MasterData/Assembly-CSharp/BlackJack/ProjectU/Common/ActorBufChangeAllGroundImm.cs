using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeAllGroundImm : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufChangeAllGroundImm(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelfOnlyGroundBuf(this, _0024em(), _0024Em());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		_0024Dm();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected void _0024Dm()
	{
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override void _0024FlC()
	{
		this._0024pp(_0024fm(), _0024HlC(), p4: false);
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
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
