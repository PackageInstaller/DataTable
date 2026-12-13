using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetStandOnSPLandform : ActorBufActiveCondStandOnSPLandformBase
{
	public ActorBufActiveCondTargetStandOnSPLandform(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	protected override BattleActorBase _0024hkC(ActorBufBase _1)
	{
		return _0024Wj(_1);
	}
}
