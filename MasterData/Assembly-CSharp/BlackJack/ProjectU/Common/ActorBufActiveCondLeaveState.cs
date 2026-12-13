using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondLeaveState : ActorBufActiveCondBase
{
	public ActorBufActiveCondLeaveState(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (!battleActorChar._0024MFC())
		{
			return battleActorChar._0024ojC();
		}
		return true;
	}
}
