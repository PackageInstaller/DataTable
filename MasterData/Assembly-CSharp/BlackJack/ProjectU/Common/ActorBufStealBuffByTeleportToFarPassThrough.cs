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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTeleportToFarPassThrough(this, 1, _0024ws(), _0024Ws());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024Us().Count >= 1;
	}

	public List<BattleActorBase> _0024Us()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override void _0024LFC()
	{
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024vs()).Categories;
		m_owner._0024bab();
		ActorBufTriggerHelper._0024cU(m_owner, _0024Us(), categories, _0024Vs());
		m_owner._0024bab();
	}

	public int _0024vs()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Vs()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024ws()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Ws()
	{
		return -1;
	}
}
