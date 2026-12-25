namespace BlackJack.ProjectU.Common;

public class ActorBufEffectTargetsCollectorBySelfOnlyFacilitie : ActorBufEffectTargetsCollectorBySelfForSpecialTarget
{
	public ActorBufEffectTargetsCollectorBySelfOnlyFacilitie(ActorBufBase p1, int p2, int p3 = 0, int p4 = 0)
		: base(p1, p2, p3, p4)
	{
	}

	protected override bool _0024XmC(BattleActorChar p1)
	{
		if (p1._0024FJC())
		{
			return p1 is BattleActorFacilitie;
		}
		return false;
	}

	protected override BattleActorChar _0024vmC(BattleGrid p1)
	{
		return p1._0024oH();
	}
}
