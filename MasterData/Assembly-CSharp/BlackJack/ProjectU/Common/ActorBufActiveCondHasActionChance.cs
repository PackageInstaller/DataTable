using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondHasActionChance : ActorBufActiveCondBase
{
	public ActorBufActiveCondHasActionChance(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar._0024LbC())
		{
			return true;
		}
		FightCtx fightCtx = battleActorChar._0024OBC();
		if (fightCtx == null)
		{
			return false;
		}
		BattleActorChar actionInitiator = fightCtx.ActionInitiator;
		if (actionInitiator == null)
		{
			return false;
		}
		return battleActorChar._0024EbC() == actionInitiator._0024EbC();
	}
}
