using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMoveGrids : ActorBufActiveCondBase
{
	private readonly bool _0024SG;

	private readonly int _0024tG;

	private readonly int _0024TG;

	public ActorBufActiveCondMoveGrids(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024SG = _1.CondParam1 == 1;
		_0024tG = _1.CondParam2;
		_0024TG = _1.CondParam3;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		int num = (_0024SG ? battleActorChar._0024fjC() : battleActorChar._0024CjC());
		return _0024tG switch
		{
			1 => num > _0024TG, 
			2 => num < _0024TG, 
			3 => num == _0024TG, 
			_ => false, 
		};
	}
}
