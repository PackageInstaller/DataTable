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

	public ActorBufActiveCondNearTargetCountCompare(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024WG = _1.CondParam1;
		_0024wG = _1.CondParam2;
		_0024yG = _1.CondParam3;
		_0024xG = _1.CondParam4;
		_0024XG = _1.CondParam5;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		int num = ActorBufTargetFilter._0024tT(_1._0024El(), battleActorChar, _0024WG, _0024xG, _1);
		int num2 = ActorBufTargetFilter._0024tT(_1._0024El(), battleActorChar, _0024WG, _0024XG, _1);
		return PropertyCompare._0024mf(_0024wG, num, num2 + _0024yG);
	}
}
