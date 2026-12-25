using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackSkillGroup : ActorBufActiveCondWithActionCtx
{
	private readonly SkillGroup _0024Qg;

	public ActorBufActiveCondAttackSkillGroup(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Qg = (SkillGroup)p1.CondParam1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		return _0024tj().CurrentContextSkill?._0024vCA(_0024Qg) ?? false;
	}
}
