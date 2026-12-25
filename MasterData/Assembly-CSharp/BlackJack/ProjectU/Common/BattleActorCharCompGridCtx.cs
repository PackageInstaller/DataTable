namespace BlackJack.ProjectU.Common;

public class BattleActorCharCompGridCtx : BattleActorCompGridCtx, IBattleActorCharCompGridCtx, IBattleActorCompGridCtx, IBattleActorComp, ICommonActorComp, IBattleActorGridCtx, IBattleActorCharGridCtx
{
	public BattleActorCharCompGridCtx(IBattleActorCompOwner p1)
		: base(p1)
	{
	}

	public bool _0024gkC(BattleGrid p1)
	{
		return true;
	}
}
