using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondDeadState : ActorBufActiveCondBase
{
	public ActorBufActiveCondDeadState(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		return _1._0024al()._0024QbC();
	}
}
