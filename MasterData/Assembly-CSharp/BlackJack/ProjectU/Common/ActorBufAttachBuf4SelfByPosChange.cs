using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfByPosChange : ActorBufAttachBuf4Self
{
	private BattleGrid _0024aH;

	public ActorBufAttachBuf4SelfByPosChange(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		if (_1 != null)
		{
			_0024aH = _1._0024SFC();
		}
	}

	public BattleGrid _0024bk()
	{
		return _0024aH;
	}
}
