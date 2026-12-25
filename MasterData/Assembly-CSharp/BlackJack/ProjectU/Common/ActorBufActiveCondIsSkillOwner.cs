using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsSkillOwner : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondIsSkillOwner(ConfigDataActorBufActiveCondInfo p1)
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
		if (fightCtx.CurStage == BattleActionStage.AfterCastSkill || fightCtx.CurStage == BattleActionStage.BeforeAttack || fightCtx.CurStage == BattleActionStage.BeforeCastSkill)
		{
			ActorSkillBase actionInitiatorActiveSkill = fightCtx.ActionInitiatorActiveSkill;
			if (actionInitiatorActiveSkill != null)
			{
				return actionInitiatorActiveSkill._0024WtC() == p1._0024al();
			}
		}
		return false;
	}
}
