using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDisperseSrcActorBuf : ActorBufDisperseBuf4Targets
{
	public ActorBufDisperseSrcActorBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		if (m_srcActorChar == null)
		{
			m_bufEffectTargetsCollector = null;
		}
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSrcActor(m_srcActorChar);
	}

	protected override int _0024KlC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
