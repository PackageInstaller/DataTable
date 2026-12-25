using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDivertBuf2SrcActorAfterCastSkill : ActorBufDivertBuf
{
	public ActorBufDivertBuf2SrcActorAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_bufFlow = m_confInfo.FuncParams.get_Item(0);
	}

	protected override void _0024flC()
	{
		if (m_srcActorChar == null)
		{
			m_bufEffectTargetsCollector = null;
		}
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSrcActor(m_srcActorChar);
	}

	protected override int _0024kmC()
	{
		return 0;
	}

	protected override int _0024KmC()
	{
		return 0;
	}

	protected override int _0024lmC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024LmC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
