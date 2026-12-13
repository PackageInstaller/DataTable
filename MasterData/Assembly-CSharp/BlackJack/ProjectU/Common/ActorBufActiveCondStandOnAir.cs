using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnAir : ActorBufActiveCondBase
{
	public ActorBufActiveCondStandOnAir(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
	}

	public override bool _0024EkC(ActorBufBase _1)
	{
		BattleActorChar battleActorChar = _1._0024al();
		if (battleActorChar != null)
		{
			BattleGrid battleGrid = battleActorChar._0024SFC();
			if (battleGrid._0024gH(MoveType.MoveType_Fly) && !battleGrid._0024gH(MoveType.MoveType_Walk))
			{
				return true;
			}
		}
		return false;
	}
}
