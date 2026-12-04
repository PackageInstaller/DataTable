using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class CommandTreasureChestTemp : CommandBase
{
	public override void OnStart()
	{
		ModelTreasureChest model = ModelFacade4All.GetModel<ModelTreasureChest>();
		if (model == null || model.GetTempCRBoxDicCount() <= 0)
		{
			DoFinish();
			return;
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("ItemBoxTimeDetailsPanelController", new ItemBoxTimeDetailsSlot(-1));
		if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("ItemBoxTimeDetailsPanelController", out var ctl))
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
		return CommandType.CommandTreasureChestTemp;
	}
}
