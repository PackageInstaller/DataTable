using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class CommandItemExpire : CommandBase
{
	public override void OnStart()
	{
		ModelItem model = ModelFacade4All.GetModel<ModelItem>();
		if (model.ExpireItemIsEmpty() || MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ItemExpirePanelController"))
		{
			model.RefreshItemExpireKey();
			DoFinish();
			return;
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemExpirePanelController");
		if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("ItemExpirePanelController", out var ctl))
		{
			IUIScreenController iUIScreenController = ctl;
			iUIScreenController.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.OutTransitionBegin, new Action<IUIScreenController>(ClosePanel));
		}
	}

	public void ClosePanel(IUIScreenController screen)
	{
		DoFinish();
		ModelFacade4All.GetModel<ModelItem>().RefreshItemExpireKey();
		screen.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(screen.OutTransitionBegin, new Action<IUIScreenController>(ClosePanel));
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandItemExpire;
	}
}
