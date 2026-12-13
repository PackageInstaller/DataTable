using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceOnDeathWithBuf : ActorBufReplaceOnDeath
{
	public ActorBufReplaceOnDeathWithBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override int _0024NHC()
	{
		return 3;
	}

	protected override int _0024qHC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024QHC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
