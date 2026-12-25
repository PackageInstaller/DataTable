using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondActiveSkillGroup : ActorBufActiveCondWithActionCtx
{
	private readonly SkillGroup _0024pg;

	public ActorBufActiveCondActiveSkillGroup(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024pg = (SkillGroup)p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		return _0024tj().ActiveSkill?._0024vCA(_0024pg) ?? false;
	}
}
