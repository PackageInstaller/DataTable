using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfOnDefaultActorActive : ActorBufAttachBuf4Self
{
	public ActorBufAttachBuf4SelfOnDefaultActorActive(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public int _0024Ak()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
