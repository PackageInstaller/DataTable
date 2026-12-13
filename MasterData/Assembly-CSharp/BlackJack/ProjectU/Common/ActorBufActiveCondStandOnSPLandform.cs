using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnSPLandform : ActorBufActiveCondStandOnSPLandformBase
{
	public ActorBufActiveCondStandOnSPLandform(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	protected override BattleActorBase _0024KFC(ActorBufBase _1)
	{
		return _1._0024al();
	}
}
