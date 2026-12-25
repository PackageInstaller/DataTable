using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufReplaceOnDeathWithBuf : ActorBufReplaceOnDeath
{
	public ActorBufReplaceOnDeathWithBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override int _0024HnC()
	{
		return 3;
	}

	protected override int _0024knC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024KnC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
