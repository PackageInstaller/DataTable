using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondAttackSkillNotBeBreak : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondAttackSkillNotBeBreak(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		if (!base._0024EkC(_1))
		{
			return false;
		}
		FightCtx fightCtx = _0024tj();
		if (fightCtx == null)
		{
			return false;
		}
		ActorSkillBase actionInitiatorActiveSkill = fightCtx.ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill != null && actionInitiatorActiveSkill._0024zdA())
		{
			return false;
		}
		return true;
	}
}
