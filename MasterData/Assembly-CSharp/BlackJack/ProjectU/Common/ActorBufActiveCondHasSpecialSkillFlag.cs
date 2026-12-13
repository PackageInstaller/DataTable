using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondHasSpecialSkillFlag : ActorBufActiveCondWithActionCtx
{
	private readonly int _0024lG;

	public ActorBufActiveCondHasSpecialSkillFlag(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024lG = _1.CondParam1;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		return _0024tj().ActiveSkill?._0024ydA(_0024lG) ?? false;
	}
}
