using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufTriggerBuffBySelfOnStage : ActorBufTriggerBuff
{
	public ActorBufTriggerBuffBySelfOnStage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024Su(), _0024Pu(), _0024qu());
	}

	private int _0024Su()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
