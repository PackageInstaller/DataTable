using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOrConvert2SrcActor : ActorBufAttachBufOrConvert
{
	protected override bool OrigRemain
	{
		get
		{
			if (m_confInfo.FuncParams.Count <= 4)
			{
				return false;
			}
			return m_confInfo.FuncParams.get_Item(4) != 0;
		}
	}

	public ActorBufAttachBufOrConvert2SrcActor(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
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

	protected override int _0024PFC()
	{
		return 0;
	}

	protected override int _0024qFC()
	{
		return 0;
	}

	protected override int _0024rFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024RFC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024YFC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024zFC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
