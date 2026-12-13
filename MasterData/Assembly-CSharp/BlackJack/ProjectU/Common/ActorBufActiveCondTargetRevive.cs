using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetRevive : ActorBufActiveCondWithActionCtx
{
	private readonly bool _0024Xh;

	public ActorBufActiveCondTargetRevive(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Xh = _1.CondParam1 == 1;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		FightCtx fightCtx = battleActorChar._0024OBC();
		if (fightCtx != null)
		{
			ActorSkillBase actionInitiatorActiveSkill = fightCtx.ActionInitiatorActiveSkill;
			if (actionInitiatorActiveSkill != null)
			{
				foreach (BattleActorBase item in actionInitiatorActiveSkill._0024LeA(_1: true))
				{
					if (!BattleTeamTypeRelationship._0024FyA(battleActorChar, item))
					{
						return true;
					}
				}
				if (!_0024Xh)
				{
					return false;
				}
				BattleActorBase battleActorBase = actionInitiatorActiveSkill._0024boC();
				if (!BattleTeamTypeRelationship._0024FyA(battleActorChar, battleActorBase))
				{
					if (battleActorBase._0024Ki())
					{
						return true;
					}
					foreach (BattleActorBase item2 in actionInitiatorActiveSkill._0024LeA(_1: false))
					{
						if (item2 == battleActorBase)
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}
}
