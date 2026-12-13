using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDivertBuf2SrcActorAfterCastSkill : ActorBufDivertBuf
{
	public ActorBufDivertBuf2SrcActorAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_bufFlow = m_confInfo.FuncParams.get_Item(0);
	}

	protected override void _0024lFC()
	{
		if (m_srcActorChar == null)
		{
			m_bufEffectTargetsCollector = null;
		}
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSrcActor(m_srcActorChar);
	}

	protected override int _0024qGC()
	{
		return 0;
	}

	protected override int _0024QGC()
	{
		return 0;
	}

	protected override int _0024rGC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024RGC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
