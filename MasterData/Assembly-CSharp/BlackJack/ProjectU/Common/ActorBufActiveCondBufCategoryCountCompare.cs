using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBufCategoryCountCompare : ActorBufActiveCondBase
{
	private readonly int _0024wg;

	private readonly int _0024Wg;

	private readonly int _0024xg;

	public ActorBufActiveCondBufCategoryCountCompare(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024wg = _1.CondParam1;
		_0024Wg = _1.CondParam2;
		_0024xg = _1.CondParam3;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		int num = battleActorChar._0024DGC(_0024wg);
		int num2 = battleActorChar._0024DGC(_0024Wg);
		return PropertyCompare._0024mf(_0024xg, num, num2);
	}
}
