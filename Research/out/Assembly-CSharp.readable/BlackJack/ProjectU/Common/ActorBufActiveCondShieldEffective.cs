using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondShieldEffective : ActorBufActiveCondBase
{
	public ActorBufActiveCondShieldEffective(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		return p1._0024al()._0024VkC() > 0;
	}
}
