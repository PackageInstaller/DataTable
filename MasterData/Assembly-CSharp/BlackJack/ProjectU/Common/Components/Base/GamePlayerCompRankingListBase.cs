namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompRankingListBase : GamePlayerCompBase, IGamePlayerCompRankingListBase, IGamePlayerComp, IGamePlayerRankingListBase
{
	protected IRankingListDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected GamePlayerCompRankingListBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_dcBase = _0024fQB()._0024nqd();
		return true;
	}
}
