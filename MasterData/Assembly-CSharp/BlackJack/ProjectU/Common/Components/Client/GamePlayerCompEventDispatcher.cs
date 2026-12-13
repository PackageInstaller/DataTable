using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompEventDispatcher : GamePlayerCompEventDispatcherBase, IGamePlayerCompEventDispatcher, IGamePlayerEventDispatcher, IGamePlayerEventDispatcherBase, IGamePlayerCompEventDispatcherBase, IGamePlayerComp
{
	private GamePlayerCompCampsite _0024Pdb;

	private GamePlayerCompMessageNotification _0024qdb;

	public GamePlayerCompEventDispatcher(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Pdb = _0024fQB()._0024ypD<GamePlayerCompCampsite>("Campsite");
		_0024qdb = _0024fQB()._0024ypD<GamePlayerCompMessageNotification>("MessageNotification");
		return true;
	}

	public void _0024vVd(Action<int> _1)
	{
		_0024Pdb.EventOnOperationInCampUnlock += _1;
	}

	public void _0024VVd(Action<int> _1)
	{
		_0024Pdb.EventOnOperationInCampUnlock -= _1;
	}

	public void _0024wVd(Action<NotificationMessage> _1)
	{
		_0024qdb.EventOnMessageNotify += _1;
	}
}
