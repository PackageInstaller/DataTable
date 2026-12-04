using System;
using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class CommandFuncOpenShow : CommandBase
{
	private int _funcId;

	public CommandFuncOpenShow Init(int funcId)
	{
		_funcId = funcId;
		return this;
	}

	public override void OnStart()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("NewFunctionUnLockPanelController", new NewFunctionUnLockParamData(_funcId));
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
		_funcId = 0;
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandFuncOpenShow;
	}
}
