using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfOnDefaultActorActive : ActorBufAttachBuf4Self
{
	public ActorBufAttachBuf4SelfOnDefaultActorActive(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public int _0024Ak()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
