using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAddStoreValueBySpecialActor : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufAddStoreValueBySpecialActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024TJ(), 0);
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected override List<Grid2D> _0024NFC()
	{
		return m_bufEffectTargetsCollector._0024dgC();
	}

	protected override void _0024LFC()
	{
		foreach (BattleActorBase item in _0024nFC())
		{
			ActorBufBase actorBufBase = item._0024QBC(_0024uJ());
			if (actorBufBase != null && actorBufBase is ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent actorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent)
			{
				actorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent._0024lS(_0024UJ(), _0024vJ());
			}
		}
	}

	protected int _0024TJ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024uJ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024UJ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected bool _0024vJ()
	{
		return m_confInfo.FuncParams.get_Item(3) != 0;
	}
}
