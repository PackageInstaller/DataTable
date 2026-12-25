using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnSPLandform : ActorBufActiveCondStandOnSPLandformBase
{
	public ActorBufActiveCondStandOnSPLandform(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	protected override BattleActorBase _0024ElC(ActorBufBase p1)
	{
		return p1._0024al();
	}
}
