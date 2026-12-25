namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRankingListBase : GamePlayerCompBase, IGamePlayerCompRankingListBase, IGamePlayerComp, IGamePlayerRankingListBase
{
	protected IRankingListDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected GamePlayerCompRankingListBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "RankingList";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_dcBase = _0024NrB()._0024prd();
		return true;
	}
}
