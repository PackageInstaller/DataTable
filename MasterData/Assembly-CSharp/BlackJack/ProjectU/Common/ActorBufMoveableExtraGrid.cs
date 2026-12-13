using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufMoveableExtraGrid : ActorBufBase
{
	public ActorBufMoveableExtraGrid(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public int _0024GP()
	{
		return Config.FuncParams.get_Item(0);
	}
}
