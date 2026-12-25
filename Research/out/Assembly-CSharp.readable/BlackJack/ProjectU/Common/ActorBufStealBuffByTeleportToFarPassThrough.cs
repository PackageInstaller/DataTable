using System.Collections.Generic;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class ActorBufStealBuffByTeleportToFarPassThrough : ActorBufTriggerable
{
	private readonly List<BattleActorBase> _0024Ij = new List<BattleActorBase>();

	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufStealBuffByTeleportToFarPassThrough(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTeleportToFarPassThrough(this, 1, _0024Ws(), _0024xs());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024vs().Count >= 1;
	}

	public List<BattleActorBase> _0024vs()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override void _0024FlC()
	{
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024Vs()).Categories;
		m_owner._0024hAb();
		ActorBufTriggerHelper._0024dU(m_owner, _0024vs(), categories, _0024ws());
		m_owner._0024hAb();
	}

	public int _0024Vs()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024ws()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024Ws()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024xs()
	{
		return -1;
	}
}
