using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDivertBufBySelf4Normal : ActorBufDivertBuf
{
	protected ActorBufDivertBufBySelf4Normal(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_bufFlow = m_confInfo.FuncParams.get_Item(5);
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024ko(), _0024MlC(), _0024nlC());
	}

	private int _0024ko()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024MlC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024nlC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024NlC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024olC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024OlC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6);
		}
		return -1;
	}

	protected override int _0024plC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return -1;
	}

	protected override int _0024PlC()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8);
		}
		return -1;
	}
}
