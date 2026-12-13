using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondSelfCareer : ActorBufActiveCondBase
{
	private readonly CareerType _0024Dh;

	public ActorBufActiveCondSelfCareer(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Dh = (CareerType)_1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar != null)
		{
			return battleActorChar._0024ibC() == _0024Dh;
		}
		return false;
	}
}
