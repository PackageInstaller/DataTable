using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActionInitiatorHasExtraMoveChance : ActorBufActiveCondBase
{
	public ActorBufActiveCondActionInitiatorHasExtraMoveChance(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (_1._0024El()._0024gzC() == null)
		{
			return false;
		}
		return _1._0024El()._0024gzC()._0024MbC();
	}
}
