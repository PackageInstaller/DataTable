using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsSkillOwnerIngoreBattleActionStage : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondIsSkillOwnerIngoreBattleActionStage(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill != null)
		{
			return activeSkill._0024ysC() == _1._0024al();
		}
		return false;
	}
}
