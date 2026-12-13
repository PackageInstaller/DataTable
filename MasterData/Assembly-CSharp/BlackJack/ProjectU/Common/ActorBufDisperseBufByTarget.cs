using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDisperseBufByTarget : ActorBufDisperseBuf4Targets
{
	protected ActorBufDisperseBufByTarget(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorByTarget(this, _0024io(), _0024Io(), _0024jo());
	}

	private int _0024io()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Io()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024jo()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024oGC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024OGC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
