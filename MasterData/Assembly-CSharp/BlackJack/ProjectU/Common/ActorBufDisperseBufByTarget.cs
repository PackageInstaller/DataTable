using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDisperseBufByTarget : ActorBufDisperseBuf4Targets
{
	protected ActorBufDisperseBufByTarget(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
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

	protected override int _0024imC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024ImC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
