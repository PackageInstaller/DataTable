using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAddStoreValueBySpecialActor : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufAddStoreValueBySpecialActor(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024TJ(), 0);
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	protected override void _0024FlC()
	{
		foreach (BattleActorBase item in _0024hlC())
		{
			ActorBufBase actorBufBase = item._0024ihC(_0024uJ());
			if (actorBufBase != null && actorBufBase is ActorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent actorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent)
			{
				actorBufStoreValueBySkillCanBeATrigerSrcFinalDamagePercent._0024LS(_0024UJ(), _0024vJ());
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
