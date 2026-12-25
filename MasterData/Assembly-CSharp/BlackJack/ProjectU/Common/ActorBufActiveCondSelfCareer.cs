using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSelfCareer : ActorBufActiveCondBase
{
	private readonly CareerType _0024Dh;

	public ActorBufActiveCondSelfCareer(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Dh = (CareerType)p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (battleActorChar != null)
		{
			return battleActorChar._0024ZgC() == _0024Dh;
		}
		return false;
	}
}
