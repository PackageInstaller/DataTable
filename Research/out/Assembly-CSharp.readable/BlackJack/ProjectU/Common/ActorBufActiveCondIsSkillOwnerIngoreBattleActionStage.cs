using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsSkillOwnerIngoreBattleActionStage : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondIsSkillOwnerIngoreBattleActionStage(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill != null)
		{
			return activeSkill._0024WtC() == p1._0024al();
		}
		return false;
	}
}
