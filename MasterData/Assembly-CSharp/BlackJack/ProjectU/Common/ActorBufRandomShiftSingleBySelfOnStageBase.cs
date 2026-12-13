using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufRandomShiftSingleBySelfOnStageBase : ActorBufRandomShiftSingleBase
{
	protected ActorBufRandomShiftSingleBySelfOnStageBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024UQ(), _0024TQ(), 1);
	}

	private int _0024UQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override bool _0024SgC()
	{
		if (m_confInfo.ActiveBattleStageType == BattleStageType.BattleStageType_AfterActionExec)
		{
			return true;
		}
		return false;
	}
}
