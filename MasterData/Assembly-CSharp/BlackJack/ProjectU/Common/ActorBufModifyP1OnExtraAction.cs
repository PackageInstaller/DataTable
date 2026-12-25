using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufModifyP1OnExtraAction : ActorBufBase
{
	public ActorBufModifyP1OnExtraAction(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public int _0024gP()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
