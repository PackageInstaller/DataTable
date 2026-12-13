using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceOnDeathWithBuf : ActorBufReplaceOnDeath
{
	public ActorBufReplaceOnDeathWithBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override int _0024kmC()
	{
		return 3;
	}

	protected override int _0024MmC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024nmC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
