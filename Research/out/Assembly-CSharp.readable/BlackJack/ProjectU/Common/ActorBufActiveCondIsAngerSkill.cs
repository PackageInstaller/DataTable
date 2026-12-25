using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsAngerSkill : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondIsAngerSkill(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		return _0024tj().ActiveSkill?._0024aTC() ?? false;
	}
}
