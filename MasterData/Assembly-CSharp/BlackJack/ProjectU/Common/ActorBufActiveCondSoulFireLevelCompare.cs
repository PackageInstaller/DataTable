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

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		int num = battleActorChar._0024BkC() - battleActorChar._0024ckC();
		return PropertyCompare._0024mf(_0024ih, num, _0024Ih);
	}
}
