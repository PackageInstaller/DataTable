using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfByPosChange : ActorBufAttachBuf4Self
{
	private BattleGrid _0024AH;

	public ActorBufAttachBuf4SelfByPosChange(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		if (p1 != null)
		{
			_0024AH = p1._0024oGC();
		}
	}

	public BattleGrid _0024bk()
	{
		return _0024AH;
	}
}
