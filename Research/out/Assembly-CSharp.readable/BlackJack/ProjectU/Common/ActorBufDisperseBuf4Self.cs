using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDisperseBuf4Self : ActorBufDisperseBuf4Targets
{
	public ActorBufDisperseBuf4Self(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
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
