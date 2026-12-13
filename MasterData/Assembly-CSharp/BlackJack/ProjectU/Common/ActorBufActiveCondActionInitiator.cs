using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActionInitiator : ActorBufActiveCondBase
{
	public ActorBufActiveCondActionInitiator(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		return _1._0024El()._0024iDd() == _1._0024al();
	}
}
