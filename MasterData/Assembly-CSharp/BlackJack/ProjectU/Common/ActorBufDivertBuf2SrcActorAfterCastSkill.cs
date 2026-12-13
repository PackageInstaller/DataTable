using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDivertBuf2SrcActorAfterCastSkill : ActorBufDivertBuf
{
	public ActorBufDivertBuf2SrcActorAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_bufFlow = m_confInfo.FuncParams.get_Item(0);
	}

	protected override void _0024HkC()
	{
		if (m_srcActorChar == null)
		{
			m_bufEffectTargetsCollector = null;
		}
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSrcActor(m_srcActorChar);
	}

	protected override int _0024MlC()
	{
		return 0;
	}

	protected override int _0024nlC()
	{
		return 0;
	}

	protected override int _0024NlC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024olC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
