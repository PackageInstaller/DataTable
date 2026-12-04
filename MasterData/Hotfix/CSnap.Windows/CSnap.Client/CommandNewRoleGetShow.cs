using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class CommandNewRoleGetShow : CommandBase
{
	private ModelItem _modelItem;

	private int roleId;

	private bool isGet;

	public override CommandType GetCommandType()
	{
		return CommandType.CommandNewRoleGetShow;
	}

	public CommandNewRoleGetShow()
	{
		_modelItem = ModelFacade4All.GetModel<ModelItem>();
	}

	public void Init(int roleId, bool isGet)
	{
		this.roleId = roleId;
		this.isGet = isGet;
	}

	public override void OnStart()
	{
		_modelItem.AddRolePopShow(roleId, isGet);
		_modelItem.CheckQueuePopShow();
		if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("NewRoleGetShowWindowController", out var ctl))
		{
			IUIScreenController iUIScreenController = ctl;
			iUIScreenController.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.OutTransitionBegin, new Action<IUIScreenController>(CloseWindow));
		}
	}

	private void CloseWindow(IUIScreenController screen)
	{
		DoFinish();
		screen.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(screen.OutTransitionBegin, new Action<IUIScreenController>(CloseWindow));
	}
}
