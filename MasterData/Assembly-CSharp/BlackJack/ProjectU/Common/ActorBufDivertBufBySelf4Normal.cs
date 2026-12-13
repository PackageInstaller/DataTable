using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDivertBufBySelf4Normal : ActorBufDivertBuf
{
	protected ActorBufDivertBufBySelf4Normal(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_bufFlow = m_confInfo.FuncParams.get_Item(5);
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024ko(), _0024qGC(), _0024QGC());
	}

	private int _0024ko()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024qGC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024QGC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024rGC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024RGC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024sGC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return -1;
	}

	protected override int _0024SGC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return -1;
	}

	protected override int _0024tGC()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return -1;
	}
}
