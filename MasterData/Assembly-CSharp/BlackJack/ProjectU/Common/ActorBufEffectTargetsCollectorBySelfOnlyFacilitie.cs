namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySelfOnlyFacilitie : ActorBufEffectTargetsCollectorBySelfForSpecialTarget
{
	public ActorBufEffectTargetsCollectorBySelfOnlyFacilitie(ActorBufBase _1, int _1, int _1 = 0, int _1 = 0)
		: base(_1, _1, _1, _1)
	{
	}

	protected override bool _0024aLC(BattleActorChar _1)
	{
		if (_1._0024JIC())
		{
			return _1 is BattleActorFacilitie;
		}
		return false;
	}

	protected override BattleActorChar _0024XlC(BattleGrid _1)
	{
		return _1._0024oH();
	}
}
