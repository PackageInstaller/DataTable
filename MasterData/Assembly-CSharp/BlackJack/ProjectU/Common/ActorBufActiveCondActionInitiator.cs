using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActionInitiator : ActorBufActiveCondBase
{
	public ActorBufActiveCondActionInitiator(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		return _1._0024El()._0024gzC() == _1._0024al();
	}
}
