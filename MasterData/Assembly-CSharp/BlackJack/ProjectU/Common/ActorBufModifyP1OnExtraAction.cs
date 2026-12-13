using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufModifyP1OnExtraAction : ActorBufBase
{
	public ActorBufModifyP1OnExtraAction(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public int _0024gP()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
