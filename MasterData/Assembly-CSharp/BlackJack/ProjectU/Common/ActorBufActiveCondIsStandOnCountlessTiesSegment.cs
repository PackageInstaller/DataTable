using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsStandOnCountlessTiesSegment : ActorBufActiveCondBase
{
	public ActorBufActiveCondIsStandOnCountlessTiesSegment(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!_1._0024al()._0024jfC())
		{
			return false;
		}
		return _1._0024al()._0024ifC().Contains(_1._0024al()._0024WbC());
	}
}
