using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondNearTargetCountCompare : ActorBufActiveCondBase
{
	private readonly int _0024wG;

	private readonly int _0024WG;

	private readonly int _0024xG;

	private readonly int _0024XG;

	private readonly int _0024yG;

	public ActorBufActiveCondNearTargetCountCompare(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024WG = p1.CondParam1;
		_0024wG = p1.CondParam2;
		_0024yG = p1.CondParam3;
		_0024xG = p1.CondParam4;
		_0024XG = p1.CondParam5;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar p2 = p1._0024al();
		int p3 = ActorBufTargetFilter._0024UT(p1._0024El(), p2, _0024WG, _0024xG, p1);
		int num = ActorBufTargetFilter._0024UT(p1._0024El(), p2, _0024WG, _0024XG, p1);
		return PropertyCompare._0024mf(_0024wG, p3, num + _0024yG);
	}
}
