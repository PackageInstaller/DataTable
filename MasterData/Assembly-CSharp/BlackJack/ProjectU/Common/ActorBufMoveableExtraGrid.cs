using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufMoveableExtraGrid : ActorBufBase
{
	public ActorBufMoveableExtraGrid(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public int _0024GP()
	{
		return Config.FuncParams.get_Item(0);
	}
}
