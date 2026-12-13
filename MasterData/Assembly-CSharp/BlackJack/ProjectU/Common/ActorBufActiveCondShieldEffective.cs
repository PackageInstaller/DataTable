using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondShieldEffective : ActorBufActiveCondBase
{
	public ActorBufActiveCondShieldEffective(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		return _1._0024al()._0024BfC() > 0;
	}
}
