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

	public ActorBufActiveCondNearbyTargetCount(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024zG = p1.CondParam1;
		_0024YG = p1.CondParam2;
		_0024ah = p1.CondParam3;
		_0024ZG = p1.CondParam4;
		_0024Ah = p1.CondParam5 > 0;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar p2 = p1._0024al();
		int p3 = ActorBufTargetFilter._0024UT(p1._0024El(), p2, _0024zG, _0024ZG, p1, _0024Ah);
		return PropertyCompare._0024mf(_0024YG, p3, _0024ah);
	}
}
