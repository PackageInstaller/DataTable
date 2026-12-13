using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsAngerSkill : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondIsAngerSkill(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		return _0024tj().ActiveSkill?._0024BSC() ?? false;
	}
}
