using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondHasActionChance : ActorBufActiveCondBase
{
	public ActorBufActiveCondHasActionChance(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar._0024HFC())
		{
			return true;
		}
		FightCtx fightCtx = battleActorChar._0024kgC();
		if (fightCtx == null)
		{
			return false;
		}
		BattleActorChar actionInitiator = fightCtx.ActionInitiator;
		if (actionInitiator == null)
		{
			return false;
		}
		return battleActorChar._0024AFC() == actionInitiator._0024AFC();
	}
}
