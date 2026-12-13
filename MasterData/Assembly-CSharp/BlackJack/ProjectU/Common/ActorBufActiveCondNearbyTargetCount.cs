using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondNearbyTargetCount : ActorBufActiveCondBase
{
	private readonly int _0024YG;

	private readonly int _0024zG;

	private readonly int _0024ZG;

	private readonly int _0024ah;

	private readonly bool _0024Ah;

	public ActorBufActiveCondNearbyTargetCount(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024zG = _1.CondParam1;
		_0024YG = _1.CondParam2;
		_0024ah = _1.CondParam3;
		_0024ZG = _1.CondParam4;
		_0024Ah = _1.CondParam5 > 0;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		int num = ActorBufTargetFilter._0024TT(_1._0024El(), battleActorChar, _0024zG, _0024ZG, _1, _0024Ah);
		return PropertyCompare._0024Lf(_0024YG, num, _0024ah);
	}
}
