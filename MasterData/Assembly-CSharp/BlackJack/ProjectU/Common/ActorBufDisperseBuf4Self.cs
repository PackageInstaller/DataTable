using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufDisperseBuf4Self : ActorBufDisperseBuf4Targets
{
	public ActorBufDisperseBuf4Self(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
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
