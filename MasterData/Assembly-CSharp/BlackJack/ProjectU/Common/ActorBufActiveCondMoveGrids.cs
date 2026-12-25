using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondMoveGrids : ActorBufActiveCondBase
{
	private readonly bool _0024SG;

	private readonly int _0024tG;

	private readonly int _0024TG;

	public ActorBufActiveCondMoveGrids(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024SG = p1.CondParam1 == 1;
		_0024tG = p1.CondParam2;
		_0024TG = p1.CondParam3;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		int num = (_0024SG ? battleActorChar._0024bkC() : battleActorChar._0024YJC());
		return _0024tG switch
		{
			1 => num > _0024TG, 
			2 => num < _0024TG, 
			3 => num == _0024TG, 
			_ => false, 
		};
	}
}
