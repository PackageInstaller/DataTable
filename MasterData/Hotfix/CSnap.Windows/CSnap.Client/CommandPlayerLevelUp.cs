using System;
using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class CommandPlayerLevelUp : CommandBase
{
	private ulong m_id;

	private uint _userId;

	private int _oldLevel;

	private int _newLevel;

	public int OldLevel
	{
		get
		{
			return _oldLevel;
		}
		set
		{
			_oldLevel = value;
		}
	}

	public int NewLevel
	{
		get
		{
			return _newLevel;
		}
		set
		{
			_newLevel = value;
		}
	}

	public uint UserId
	{
		get
		{
			return _userId;
		}
		set
		{
			_userId = value;
		}
	}

	public override void OnStart()
	{
		if (_oldLevel >= _newLevel)
		{
			DoFinish();
			return;
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen("PlayerLvUpPanelController", new PlayerLevelParamData(OldLevel, NewLevel));
		if (MonoSingleton<UIViewManager>.Instance.GetRegisteredScreen("PlayerLvUpPanelController", out var ctl))
		{
			IUIScreenController iUIScreenController = ctl;
			iUIScreenController.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Combine(iUIScreenController.OutTransitionBegin, new Action<IUIScreenController>(ClosePanel));
		}
	}

	public void ClosePanel(IUIScreenController screen)
	{
		ModelFacade4All.GetModel<ModelPlayer>().ClearCommandPlayerLevelUp();
		DoFinish();
		screen.OutTransitionBegin = (Action<IUIScreenController>)Delegate.Remove(screen.OutTransitionBegin, new Action<IUIScreenController>(ClosePanel));
	}

	public override void OnRecycle()
	{
		base.OnRecycle();
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandPlayerLevelUp;
	}
}
