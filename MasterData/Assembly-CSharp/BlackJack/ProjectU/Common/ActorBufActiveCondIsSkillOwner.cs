using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondIsSkillOwner : ActorBufActiveCondWithActionCtx
{
	public ActorBufActiveCondIsSkillOwner(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		if (!base._0024iFC(_1))
		{
			return false;
		}
		FightCtx fightCtx = _0024tj();
		if (fightCtx.CurStage == BattleActionStage.AfterCastSkill || fightCtx.CurStage == BattleActionStage.BeforeAttack || fightCtx.CurStage == BattleActionStage.BeforeCastSkill)
		{
			ActorSkillBase actionInitiatorActiveSkill = fightCtx.ActionInitiatorActiveSkill;
			if (actionInitiatorActiveSkill != null)
			{
				return actionInitiatorActiveSkill._0024boC() == _1._0024al();
			}
		}
		return false;
	}
}
