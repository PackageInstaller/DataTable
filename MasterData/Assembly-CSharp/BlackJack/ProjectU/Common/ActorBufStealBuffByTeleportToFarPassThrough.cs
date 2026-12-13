using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorBufStealBuffByTeleportToFarPassThrough : ActorBufTriggerable
{
	private readonly List<BattleActorBase> _0024ij = new List<BattleActorBase>();

	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufStealBuffByTeleportToFarPassThrough(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTeleportToFarPassThrough(this, 1, _0024Vs(), _0024ws());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024us().Count >= 1;
	}

	public List<BattleActorBase> _0024us()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override void _0024ikC()
	{
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Us()).Categories;
		m_owner._0024Cab();
		ActorBufTriggerHelper._0024BU(m_owner, _0024us(), categories, _0024vs());
		m_owner._0024Cab();
	}

	public int _0024Us()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024vs()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024Vs()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024ws()
	{
		return -1;
	}
}
