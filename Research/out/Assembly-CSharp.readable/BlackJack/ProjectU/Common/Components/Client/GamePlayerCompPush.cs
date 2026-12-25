using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompPush : GamePlayerCompPushBase, IGamePlayerCompPush, IGamePlayerCompPushBase, IGamePlayerComp, IGamePlayerPushBase, IGamePlayerPush
{
	private IPushDataContainer _0024hEb;

	public GamePlayerCompPush(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024hEb = _0024NrB()._0024erd() as IPushDataContainer;
		return true;
	}

	public IEnumerable<SystemPushType> _0024IaD()
	{
		return _0024hEb._0024XFE();
	}

	public bool _0024jaD()
	{
		return _0024hEb._0024zFE();
	}

	public void _0024JaD()
	{
		_0024hEb._0024ZFE();
	}
}
