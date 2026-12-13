using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf2SrcActor : ActorBufAttachBuf2Targets
{
	public ActorBufAttachBuf2SrcActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		if (m_srcActorChar == null)
		{
			m_bufEffectTargetsCollector = null;
		}
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSrcActor(m_srcActorChar);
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
