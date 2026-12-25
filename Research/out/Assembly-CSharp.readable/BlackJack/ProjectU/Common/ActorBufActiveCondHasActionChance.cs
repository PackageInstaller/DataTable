using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondHasActionChance : ActorBufActiveCondBase
{
	public ActorBufActiveCondHasActionChance(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (battleActorChar._0024dGC())
		{
			return true;
		}
		FightCtx fightCtx = battleActorChar._0024ghC();
		if (fightCtx == null)
		{
			return false;
		}
		BattleActorChar actionInitiator = fightCtx.ActionInitiator;
		if (actionInitiator == null)
		{
			return false;
		}
		return battleActorChar._0024wgC() == actionInitiator._0024wgC();
	}
}
