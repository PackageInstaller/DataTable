namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompStorySummaryBase : GamePlayerCompBase, IGamePlayerCompStorySummaryBase, IGamePlayerComp, IGamePlayerStorySummaryBase
{
	private IStorySummaryDataContainerBase _0024TMb;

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
		_0024TMb = _0024kPB()._0024qmd();
		return true;
	}

	public int _0024NXd(int _1)
	{
		return _0024TMb._0024kBE(_1);
	}

	protected void _0024mGc(int _1, int _1)
	{
		_0024TMb._0024KBE(_1, _1);
	}
}
