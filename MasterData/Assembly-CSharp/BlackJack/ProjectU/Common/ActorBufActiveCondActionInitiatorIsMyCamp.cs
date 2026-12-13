using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActionInitiatorIsMyCamp : ActorBufActiveCondBase
{
	public ActorBufActiveCondActionInitiatorIsMyCamp(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (_1._0024El()._0024iDd() == null)
		{
			return false;
		}
		return _1._0024El()._0024iDd()._0024gFC() == _1._0024al()._0024gFC();
	}
}
