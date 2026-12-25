using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondLeaveState : ActorBufActiveCondBase
{
	public ActorBufActiveCondLeaveState(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (!battleActorChar._0024iGC())
		{
			return battleActorChar._0024kkC();
		}
		return true;
	}
}
