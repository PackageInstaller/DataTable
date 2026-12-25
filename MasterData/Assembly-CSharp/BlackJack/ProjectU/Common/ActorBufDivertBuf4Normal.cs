using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDivertBuf4Normal : ActorBufDivertBuf
{
	protected ActorBufDivertBuf4Normal(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
		m_bufFlow = m_confInfo.FuncParams.get_Item(0);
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
		if (m_confInfo.FuncParams.Count > 5)
		{
			return m_confInfo.FuncParams.get_Item(5);
		}
		return -1;
	}

	protected override int _0024MmC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return -1;
	}

	protected override int _0024nmC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return -1;
	}
}
