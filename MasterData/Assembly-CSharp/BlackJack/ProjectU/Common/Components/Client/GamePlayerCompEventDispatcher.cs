using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompEventDispatcher : GamePlayerCompEventDispatcherBase, IGamePlayerCompEventDispatcher, IGamePlayerEventDispatcher, IGamePlayerEventDispatcherBase, IGamePlayerCompEventDispatcherBase, IGamePlayerComp
{
	private GamePlayerCompCampsite _0024ubb;

	private GamePlayerCompMessageNotification _0024Ubb;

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
		_0024ubb = _0024kPB()._0024ikD<GamePlayerCompCampsite>("Campsite");
		_0024Ubb = _0024kPB()._0024ikD<GamePlayerCompMessageNotification>("MessageNotification");
		return true;
	}

	public void _0024rrd(Action<int> _1)
	{
		_0024ubb.EventOnOperationInCampUnlock += _1;
	}

	public void _0024Rrd(Action<int> _1)
	{
		_0024ubb.EventOnOperationInCampUnlock -= _1;
	}

	public void _0024srd(Action<NotificationMessage> _1)
	{
		_0024Ubb.EventOnMessageNotify += _1;
	}
}
