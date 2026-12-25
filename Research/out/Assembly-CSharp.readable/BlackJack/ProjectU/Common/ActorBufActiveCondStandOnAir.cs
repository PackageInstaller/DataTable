using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnAir : ActorBufActiveCondBase
{
	public ActorBufActiveCondStandOnAir(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorChar battleActorChar = p1._0024al();
		if (battleActorChar != null)
		{
			BattleGrid battleGrid = battleActorChar._0024oGC();
			if (battleGrid._0024gH(MoveType.MoveType_Fly) && !battleGrid._0024gH(MoveType.MoveType_Walk))
			{
				return true;
			}
		}
		return false;
	}
}
