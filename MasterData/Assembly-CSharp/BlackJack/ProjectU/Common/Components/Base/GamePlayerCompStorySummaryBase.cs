namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompStorySummaryBase : GamePlayerCompBase, IGamePlayerCompStorySummaryBase, IGamePlayerComp, IGamePlayerStorySummaryBase
{
	private IStorySummaryDataContainerBase _0024upb;

	protected GamePlayerCompStorySummaryBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		_0024upb = _0024fQB()._0024tQd();
		return true;
	}

	public int _0024XcD(int _1)
	{
		return _0024upb._0024SiE(_1);
	}

	protected void _0024Ljc(int _1, int _1)
	{
		_0024upb._0024tiE(_1, _1);
	}
}
