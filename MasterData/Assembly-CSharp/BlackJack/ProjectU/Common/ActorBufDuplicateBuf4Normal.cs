using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDuplicateBuf4Normal : ActorBufDuplicateBuf
{
	public ActorBufDuplicateBuf4Normal(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
		m_bufFlow = m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024SlC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024tlC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024TlC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024ulC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}
}
