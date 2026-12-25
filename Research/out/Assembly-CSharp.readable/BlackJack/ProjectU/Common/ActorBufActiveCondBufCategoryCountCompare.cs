using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondBufCategoryCountCompare : ActorBufActiveCondBase
{
	private readonly int _0024wg;

	private readonly int _0024Wg;

	private readonly int _0024xg;

	public ActorBufActiveCondBufCategoryCountCompare(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024wg = p1.CondParam1;
		_0024Wg = p1.CondParam2;
		_0024xg = p1.CondParam3;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		int p2 = battleActorChar._0024ZhC(_0024wg);
		int p3 = battleActorChar._0024ZhC(_0024Wg);
		return PropertyCompare._0024mf(_0024xg, p2, p3);
	}
}
