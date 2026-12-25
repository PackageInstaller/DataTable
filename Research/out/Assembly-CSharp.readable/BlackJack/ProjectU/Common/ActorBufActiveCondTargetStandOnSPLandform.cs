using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetStandOnSPLandform : ActorBufActiveCondStandOnSPLandformBase
{
	public ActorBufActiveCondTargetStandOnSPLandform(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	protected override BattleActorBase _0024ElC(ActorBufBase p1)
	{
		return _0024Wj(p1);
	}
}
