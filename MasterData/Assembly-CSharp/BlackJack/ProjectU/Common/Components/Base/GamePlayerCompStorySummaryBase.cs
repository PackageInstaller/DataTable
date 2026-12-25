namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompStorySummaryBase : GamePlayerCompBase, IGamePlayerCompStorySummaryBase, IGamePlayerComp, IGamePlayerStorySummaryBase
{
	private IStorySummaryDataContainerBase _0024RPb;

	protected GamePlayerCompStorySummaryBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "StorySummary";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024RPb = _0024NrB()._0024vRd();
		return true;
	}

	public int _0024ZdD(int p1)
	{
		return _0024RPb._0024jJE(p1);
	}

	protected void _0024ZJc(int p1, int p2)
	{
		_0024RPb._0024JJE(p1, p2);
	}
}
