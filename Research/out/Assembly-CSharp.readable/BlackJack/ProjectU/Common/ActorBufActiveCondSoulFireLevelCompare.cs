using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSoulFireLevelCompare : ActorBufActiveCondBase
{
	private readonly int _0024ih;

	private readonly int _0024Ih;

	public ActorBufActiveCondSoulFireLevelCompare(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024ih = p1.CondParam1;
		_0024Ih = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		int p2 = battleActorChar._0024zKC() - battleActorChar._0024ZKC();
		return PropertyCompare._0024mf(_0024ih, p2, _0024Ih);
	}
}
