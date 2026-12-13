using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompPush : GamePlayerCompPushBase, IGamePlayerCompPush, IGamePlayerCompPushBase, IGamePlayerComp, IGamePlayerPushBase, IGamePlayerPush
{
	private IPushDataContainer _0024ncb;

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
		_0024ncb = _0024kPB()._0024zld() as IPushDataContainer;
		return true;
	}

	public IEnumerable<SystemPushType> _0024Wud()
	{
		return _0024ncb._0024YXe();
	}

	public bool _0024xud()
	{
		return _0024ncb._0024aye();
	}

	public void _0024Xud()
	{
		_0024ncb._0024Aye();
	}
}
