using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompPush : GamePlayerCompPushBase, IGamePlayerCompPush, IGamePlayerCompPushBase, IGamePlayerComp, IGamePlayerPushBase, IGamePlayerPush
{
	private IPushDataContainer _0024Jeb;

	public GamePlayerCompPush(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Jeb = _0024fQB()._0024cqd() as IPushDataContainer;
		return true;
	}

	public IEnumerable<SystemPushType> _0024Gzd()
	{
		return _0024Jeb._0024hEE();
	}

	public bool _0024hzd()
	{
		return _0024Jeb._0024IEE();
	}

	public void _0024Hzd()
	{
		_0024Jeb._0024jEE();
	}
}
