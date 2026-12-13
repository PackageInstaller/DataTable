using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorBufStealBuffByMovePassThroughTarget : ActorBufTriggerable
{
	private readonly List<BattleActorBase> _0024Hj = new List<BattleActorBase>();

	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufStealBuffByMovePassThroughTarget(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByMovePassThrough(this, 1, _0024Ss(), _0024ts());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024rs().Count >= 1;
	}

	public List<BattleActorBase> _0024rs()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override void _0024ikC()
	{
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Rs()).Categories;
		m_owner._0024Cab();
		ActorBufTriggerHelper._0024BU(m_owner, _0024rs(), categories, _0024ss());
		m_owner._0024Cab();
	}

	public int _0024Rs()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024ss()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024Ss()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024ts()
	{
		return -1;
	}
}
