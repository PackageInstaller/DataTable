using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsStandOnCountlessTiesSegment : ActorBufActiveCondBase
{
	public ActorBufActiveCondIsStandOnCountlessTiesSegment(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!_1._0024al()._0024FJC())
		{
			return false;
		}
		return _1._0024al()._0024EJC().Contains(_1._0024al()._0024SFC());
	}
}
