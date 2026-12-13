using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf2MyKillerOnDeath : ActorBufAttachBuf2Targets
{
	public ActorBufAttachBuf2MyKillerOnDeath(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificMyKiller(this);
	}

	protected override int _0024rFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024RFC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
