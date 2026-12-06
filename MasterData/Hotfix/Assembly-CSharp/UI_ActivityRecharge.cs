using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_ActivityRecharge : UIBase
{
	private static readonly string BANNER_PATH = "ActivityTask";

	[Header("倒计时")]
	public UILabel uiLabel_rest;

	[Header("任务列表")]
	public UICtrl_ActivityRechargeList uiCtrl_taskList;

	[Header("一键领取")]
	public UI2DSprite uiSprite_oneKey;

	private Ctrl_ActivityRecharge _ctrl;

	private long _deadline;

	private bool _autoGet;

	private List<int> _listState = new List<int>();

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityRecharge_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityRecharge_RefreshState>(CallBack_RefreshState);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityRecharge>();
		GLMisc.SetSpriteGray(uiSprite_oneKey, in_gray: true);
		_deadline = 0L;
		_autoGet = false;
		_listState.Clear();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityRecharge_RefreshDeadline>(CallBack_RefreshDeadline);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityRecharge_RefreshState>(CallBack_RefreshState);
	}

	public override void RequestData()
	{
		base.RequestData();
		if (_ctrl != null)
		{
			_ctrl.RP_RequestData();
		}
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Task", PrefabName);
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		RefreshCountDown();
	}

	public void CB_GetAllReward()
	{
		if (!_autoGet)
		{
			_autoGet = true;
			tryAuToGet();
		}
	}

	private void RefreshCountDown()
	{
		if (_deadline <= 0)
		{
			return;
		}
		long num = _deadline - Misc.GetServerTime_tsSec();
		if (num > 0)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(num);
			if (timeSpan.TotalHours > 24.0)
			{
				uiLabel_rest.text = string.Format(Localization.Get("UI_MaiQi_CountDown"), timeSpan.Days, timeSpan.Hours);
			}
			else
			{
				uiLabel_rest.text = string.Format(Localization.Get("UI_MaiQi_CountDown2"), timeSpan.Hours, timeSpan.Minutes);
			}
		}
		else
		{
			uiLabel_rest.text = "--";
		}
	}

	private void CallBack_RefreshDeadline(long deadline)
	{
		if (deadline > 0)
		{
			uiLabel_rest.text = Misc.Timestamp2FormattedString(deadline, "yyyy/MM/dd HH:mm");
		}
		else
		{
			uiLabel_rest.text = "--";
		}
		RefreshCountDown();
	}

	private void CallBack_RefreshState(List<GameData_ActivityShopPayExt> listStage, List<int> listState, int prog)
	{
		bool flag = false;
		if (listState != null)
		{
			for (int i = 0; i < listState.Count; i++)
			{
				if (listState.get_Item(i) == 1)
				{
					flag = true;
					break;
				}
			}
			_listState = listState;
		}
		GLMisc.SetSpriteGray(uiSprite_oneKey, !flag);
		if (!flag)
		{
			_autoGet = false;
		}
		uiCtrl_taskList.RefreshData(listStage, listState, prog);
		tryAuToGet();
	}

	private void tryAuToGet()
	{
		if (!_autoGet)
		{
			return;
		}
		for (int i = 0; i < _listState.Count; i++)
		{
			if (_listState.get_Item(i) == 1)
			{
				if (_ctrl != null)
				{
					_ctrl.RP_GetReward(i);
				}
				break;
			}
		}
	}
}
