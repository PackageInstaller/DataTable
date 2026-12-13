using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompActivityCamp : GamePlayerCompActivityCampBase, IGamePlayerCompActivityCamp, IGamePlayerCompActivityCampBase, IGamePlayerComp, IGamePlayerActivityCampBase, IGamePlayerActivityCamp
{
	private IActivityCampDataContainer _0024AAb;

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
		_0024AAb = _0024kPB()._0024qLd() as IActivityCampDataContainer;
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public void _0024sod(int _1, int _1, sbyte _1)
	{
		if (_0024CkB(_1, _1) && !_0024qbD(_1))
		{
			_0024SbD(_1, _1, _1);
		}
	}
}
