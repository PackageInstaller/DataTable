using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class CommandVIPCardShow : CommandBase
{
	public override void OnStart()
	{
		ModelVIP model = ModelFacade4All.GetModel<ModelVIP>();
		if (model == null || !model.IsCheckCardValidity())
		{
			DoFinish();
			return;
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("PopVIPCardShowPanelController");
		if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("PopVIPCardShowPanelController", out var ctl))
		{
			IUIScreenController iUIScreenController = ctl;
			iUIScreenController.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.OutTransitionBegin, new Action<IUIScreenController>(ClosePanel));
		}
	}

	public void ClosePanel(IUIScreenController screen)
	{
		DoFinish();
		screen.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(screen.OutTransitionBegin, new Action<IUIScreenController>(ClosePanel));
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandVIPCardShow;
	}
}
