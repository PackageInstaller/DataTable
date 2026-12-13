using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSoulFireLevelCompare : ActorBufActiveCondBase
{
	private readonly int _0024ih;

	private readonly int _0024Ih;

	public ActorBufActiveCondSoulFireLevelCompare(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024ih = _1.CondParam1;
		_0024Ih = _1.CondParam2;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		int num = battleActorChar._0024fFC() - battleActorChar._0024FFC();
		return PropertyCompare._0024Lf(_0024ih, num, _0024Ih);
	}
}
