using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTriggerBuffBySelfOnStage : ActorBufTriggerBuff
{
	public ActorBufTriggerBuffBySelfOnStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024su(), _0024pu(), _0024Pu());
	}

	private int _0024su()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
