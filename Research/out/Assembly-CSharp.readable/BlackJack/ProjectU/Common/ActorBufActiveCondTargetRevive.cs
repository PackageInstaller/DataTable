using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondTargetRevive : ActorBufActiveCondWithActionCtx
{
	private readonly bool _0024yh;

	public ActorBufActiveCondTargetRevive(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024yh = p1.CondParam1 == 1;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		FightCtx fightCtx = battleActorChar._0024ghC();
		if (fightCtx != null)
		{
			ActorSkillBase actionInitiatorActiveSkill = fightCtx.ActionInitiatorActiveSkill;
			if (actionInitiatorActiveSkill != null)
			{
				foreach (BattleActorBase item in actionInitiatorActiveSkill._0024oeA(p1: true))
				{
					if (!BattleTeamTypeRelationship._0024bYA(battleActorChar, item))
					{
						return true;
					}
				}
				if (!_0024yh)
				{
					return false;
				}
				BattleActorBase battleActorBase = actionInitiatorActiveSkill._0024WtC();
				if (!BattleTeamTypeRelationship._0024bYA(battleActorChar, battleActorBase))
				{
					if (battleActorBase._0024Ki())
					{
						return true;
					}
					foreach (BattleActorBase item2 in actionInitiatorActiveSkill._0024oeA(p1: false))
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
