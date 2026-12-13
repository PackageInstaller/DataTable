using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackSkillGroup : ActorBufActiveCondWithActionCtx
{
	private readonly SkillGroup _0024Qg;

	public ActorBufActiveCondAttackSkillGroup(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Qg = (SkillGroup)_1.CondParam1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		return _0024tj().CurrentContextSkill?._0024SCA(_0024Qg) ?? false;
	}
}
