using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompEventDispatcher : GamePlayerCompEventDispatcherBase, IGamePlayerCompEventDispatcher, IGamePlayerEventDispatcher, IGamePlayerEventDispatcherBase, IGamePlayerCompEventDispatcherBase, IGamePlayerComp
{
	private GamePlayerCompCampsite _0024nDb;

	private GamePlayerCompMessageNotification _0024NDb;

	public GamePlayerCompEventDispatcher(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024nDb = _0024NrB()._0024aQD<GamePlayerCompCampsite>("Campsite");
		_0024NDb = _0024NrB()._0024aQD<GamePlayerCompMessageNotification>("MessageNotification");
		return true;
	}

	public void _0024xWd(Action<int> p1)
	{
		_0024nDb.EventOnOperationInCampUnlock += p1;
	}

	public void _0024XWd(Action<int> p1)
	{
		_0024nDb.EventOnOperationInCampUnlock -= p1;
	}

	public void _0024yWd(Action<NotificationMessage> p1)
	{
		_0024NDb.EventOnMessageNotify += p1;
	}
}
