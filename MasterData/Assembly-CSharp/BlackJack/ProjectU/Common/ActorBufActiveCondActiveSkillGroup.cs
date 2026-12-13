using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillGroup : ActorBufActiveCondWithActionCtx
{
	private readonly SkillGroup _0024pg;

	public ActorBufActiveCondActiveSkillGroup(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024pg = (SkillGroup)_1.CondParam1;
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		return _0024tj().ActiveSkill?._0024qCA(_0024pg) ?? false;
	}
}
