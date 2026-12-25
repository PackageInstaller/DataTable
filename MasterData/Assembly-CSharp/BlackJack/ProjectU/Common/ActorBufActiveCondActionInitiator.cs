using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActionInitiator : ActorBufActiveCondBase
{
	public ActorBufActiveCondActionInitiator(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		return p1._0024El()._0024kEd() == p1._0024al();
	}
}
