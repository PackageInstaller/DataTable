using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDivertBufBySelf4Normal : ActorBufDivertBuf
{
	protected ActorBufDivertBufBySelf4Normal(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_bufFlow = m_confInfo.FuncParams.get_Item(5);
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024ko(), _0024kmC(), _0024KmC());
	}

	private int _0024ko()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024kmC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024KmC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024lmC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024LmC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024mmC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return -1;
	}

	protected override int _0024MmC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return -1;
	}

	protected override int _0024nmC()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return -1;
	}
}
