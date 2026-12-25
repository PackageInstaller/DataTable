using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTriggerBuffBySelfOnStage : ActorBufTriggerBuff
{
	public ActorBufTriggerBuffBySelfOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Tu(), _0024Qu(), _0024ru());
	}

	private int _0024Tu()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
