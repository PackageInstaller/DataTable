using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActionInitiatorIsMyCamp : ActorBufActiveCondBase
{
	public ActorBufActiveCondActionInitiatorIsMyCamp(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (p1._0024El()._0024kEd() == null)
		{
			return false;
		}
		return p1._0024El()._0024kEd()._0024BGC() == p1._0024al()._0024BGC();
	}
}
