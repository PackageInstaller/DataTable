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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByMovePassThrough(this, 1, _0024ts(), _0024Ts());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024Rs().Count >= 1;
	}

	public List<BattleActorBase> _0024Rs()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override void _0024LFC()
	{
		RepeatedField<BufCategory> categories = ConfigDataLoader.Instance.GetConfigDataBufCategorySetInfo(_0024ss()).Categories;
		m_owner._0024bab();
		ActorBufTriggerHelper._0024cU(m_owner, _0024Rs(), categories, _0024Ss());
		m_owner._0024bab();
	}

	public int _0024ss()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024Ss()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected int _0024ts()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024Ts()
	{
		return -1;
	}
}
