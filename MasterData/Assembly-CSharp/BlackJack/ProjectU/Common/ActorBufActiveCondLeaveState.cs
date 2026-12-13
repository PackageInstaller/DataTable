using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondLeaveState : ActorBufActiveCondBase
{
	public ActorBufActiveCondLeaveState(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (!battleActorChar._0024QbC())
		{
			return battleActorChar._0024sEC();
		}
		return true;
	}
}
