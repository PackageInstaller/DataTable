using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackSkillNotBeBreak : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondAttackSkillNotBeBreak(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		if (!base._0024clC(p1))
		{
			return false;
		}
		FightCtx fightCtx = _0024tj();
		if (fightCtx == null)
		{
			return false;
		}
		ActorSkillBase actionInitiatorActiveSkill = fightCtx.ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null && actionInitiatorActiveSkill._0024eDA())
		{
			return false;
		}
		return true;
	}
}
