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

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024TJ(), 0);
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
	}

	protected override void _0024ikC()
	{
		foreach (BattleActorBase item in _0024JkC())
		{
			ActorBufBase actorBufBase = item._0024mgC(_0024uJ());
			if (actorBufBase != null && actorBufBase is ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent actorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent)
			{
				actorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent._0024KS(_0024UJ(), _0024vJ());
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
