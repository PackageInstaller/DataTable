using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnAir : ActorBufActiveCondBase
{
	public ActorBufActiveCondStandOnAir(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar != null)
		{
			BattleGrid battleGrid = battleActorChar._0024WbC();
			if (battleGrid._0024FH(MoveType.MoveType_Fly) && !battleGrid._0024FH(MoveType.MoveType_Walk))
			{
				return true;
			}
		}
		return false;
	}
}
