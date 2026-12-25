using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetIsSummon : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondTargetIsSummon(ConfigDataActorBufActiveCondInfo p1)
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
		if (activeSkill == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = null;
		if (activeSkill._0024WtC() != p1._0024al())
		{
			battleActorBase = activeSkill._0024WtC();
		}
		else if (activeSkill._0024cEA().Count > 0)
		{
			battleActorBase = activeSkill._0024cEA().get_Item(0);
		}
		if (battleActorBase == null)
		{
			return false;
		}
		return battleActorBase.Master != null;
	}
}
