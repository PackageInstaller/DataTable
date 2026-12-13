using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetIsSummon : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondTargetIsSummon(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		ActorSkillBase activeSkill = _0024tj().ActiveSkill;
		if (activeSkill == null)
		{
			return false;
		}
		BattleActorBase battleActorBase = null;
		if (activeSkill._0024boC() != _1._0024al())
		{
			battleActorBase = activeSkill._0024boC();
		}
		else if (activeSkill._0024ZeA().Count > 0)
		{
			battleActorBase = activeSkill._0024ZeA().get_Item(0);
		}
		if (battleActorBase == null)
		{
			return false;
		}
		return battleActorBase.Master != null;
	}
}
