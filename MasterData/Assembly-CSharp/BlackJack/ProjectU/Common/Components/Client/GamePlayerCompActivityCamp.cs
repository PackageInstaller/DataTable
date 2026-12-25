using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompActivityCamp : GamePlayerCompActivityCampBase, IGamePlayerCompActivityCamp, IGamePlayerCompActivityCampBase, IGamePlayerComp, IGamePlayerActivityCampBase, IGamePlayerActivityCamp
{
	private IActivityCampDataContainer _0024TCb;

	public GamePlayerCompActivityCamp(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024TCb = _0024NrB()._0024vrd() as IActivityCampDataContainer;
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public void _0024yTd(int p1, int p2, sbyte p3)
	{
		if (_0024kLB(p2, p3) && !_0024QhD(p2))
		{
			_0024thD(p1, p2, p3);
		}
	}
}
