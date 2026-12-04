using System;
using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class CommandActivityFuncOpenShow : CommandBase
{
	private int _actId;

	public CommandActivityFuncOpenShow(int actId)
	{
		_actId = actId;
	}

	public override void OnStart()
	{
		NewFunctionUnLockParamData newFunctionUnLockParamData = new NewFunctionUnLockParamData(_actId);
		newFunctionUnLockParamData.uiStyle = 1;
		MonoSingleton<UIViewManager>.Instance.OpenScreen("NewFunctionUnLockPanelController", newFunctionUnLockParamData);
		if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("NewFunctionUnLockPanelController", out var ctl))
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

	public override void OnRecycle()
	{
		base.OnRecycle();
		_actId = 0;
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandActivityFuncOpenShow;
	}
}
