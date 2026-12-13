using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufRandomShiftSingleBySelfOnStageBase : ActorBufRandomShiftSingleBase
{
	protected ActorBufRandomShiftSingleBySelfOnStageBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024uQ(), _0024tQ(), 1);
	}

	private int _0024uQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override bool _0024pKC()
	{
		if (m_confInfo.ActiveBattleStageType == BattleStageType.BattleStageType_AfterActionExec)
		{
			return true;
		}
		return false;
	}
}
