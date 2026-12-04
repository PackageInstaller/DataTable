using System;
using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class CommandAnnouncement : CommandBase
{
	public override void OnStart()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("AnnouncementPanelController");
		if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("AnnouncementPanelController", out var ctl))
		{
			IUIScreenController iUIScreenController = ctl;
			iUIScreenController.OutTransitionFinished = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.OutTransitionFinished, new Action<IUIScreenController>(CloseAnnWindow));
		}
	}

	private void CloseAnnWindow(IUIScreenController screen)
	{
		DoFinish();
		screen.OutTransitionFinished = (Action<IUIScreenController>)Delegate.Remove(screen.OutTransitionFinished, new Action<IUIScreenController>(CloseAnnWindow));
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandAnnouncement;
	}
}
