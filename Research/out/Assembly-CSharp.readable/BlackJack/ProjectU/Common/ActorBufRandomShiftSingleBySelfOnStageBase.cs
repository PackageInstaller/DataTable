using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufRandomShiftSingleBySelfOnStageBase : ActorBufRandomShiftSingleBase
{
	protected ActorBufRandomShiftSingleBySelfOnStageBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024vQ(), _0024uQ(), 1);
	}

	private int _0024vQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public override bool _0024MLC()
	{
		if (m_confInfo.ActiveBattleStageType == BattleStageType.BattleStageType_AfterActionExec)
		{
			return true;
		}
		return false;
	}
}
