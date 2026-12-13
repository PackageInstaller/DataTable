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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelfOnlyGroundBuf(this, _0024em(), _0024Em());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		_0024Dm();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected void _0024Dm()
	{
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override void _0024LFC()
	{
		this._0024pp(_0024fm(), _0024NFC(), _1: false);
	}

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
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
