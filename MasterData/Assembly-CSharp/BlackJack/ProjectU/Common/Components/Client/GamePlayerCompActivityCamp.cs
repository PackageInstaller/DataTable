using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompActivityCamp : GamePlayerCompActivityCampBase, IGamePlayerCompActivityCamp, IGamePlayerCompActivityCampBase, IGamePlayerComp, IGamePlayerActivityCampBase, IGamePlayerActivityCamp
{
	private IActivityCampDataContainer _0024wcb;

	public GamePlayerCompActivityCamp(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024wcb = _0024fQB()._0024tqd() as IActivityCampDataContainer;
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public void _0024wSd(int _1, int _1, sbyte _1)
	{
		if (_0024BlB(_1, _1) && !_0024OgD(_1))
		{
			_0024rgD(_1, _1, _1);
		}
	}
}
