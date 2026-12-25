using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDisperseSrcActorBuf : ActorBufDisperseBuf4Targets
{
	public ActorBufDisperseSrcActorBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		if (m_srcActorChar == null)
		{
			m_bufEffectTargetsCollector = null;
		}
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSrcActor(m_srcActorChar);
	}

	protected override int _0024imC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024ImC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
