using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_ActivityConsume : UIBase
{
	private static readonly string BANNER_PATH = "ActivityTask";

	[Header("倒计时")]
	public UILabel uiLabel_rest;

	[Header("任务列表")]
	public UICtrl_ActivityComsumeList uiCtrl_taskList;

	[Header("最终奖励")]
	public UILabel uiLabel_prog;

	public UIComponent_RewardItem uiComponent_rewardItem;

	public GameObject uiObj_unreach;

	public GameObject uiObj_reachable;

	public GameObject uiObj_reached;

	[Header("一键领取")]
	public UI2DSprite uiSprite_oneKey;

	private long _deadline;

	private Ctrl_ActivityConsume _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityConsume_Task_RefreshTaskInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityConsume_Task_RefreshTaskList>(CallBack_RefreshTask);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityConsume_Task_RefreshTaskData>(CallBack_RefreshTaskData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityConsume_Task_RefreshFinishReward>(CallBack_RefreshFinishReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityConsume_Task_RefreshOneKeyButton>(CallBack_RefreshOneKeyButton);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityConsume>();
		uiLabel_prog.text = "(--/--)";
		GLMisc.SetActive(uiObj_unreach, in_enable: true);
		GLMisc.SetActive(uiObj_reachable, in_enable: false);
		GLMisc.SetActive(uiObj_reached, in_enable: false);
		GLMisc.SetSpriteGray(uiSprite_oneKey, in_gray: true);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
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

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityConsume_Task_RefreshTaskInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityConsume_Task_RefreshTaskList>(CallBack_RefreshTask);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityConsume_Task_RefreshTaskData>(CallBack_RefreshTaskData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityConsume_Task_RefreshFinishReward>(CallBack_RefreshFinishReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityConsume_Task_RefreshOneKeyButton>(CallBack_RefreshOneKeyButton);
	}

	public void CB_GetAllReward()
	{
		_ctrl.RP_GetAllReward();
	}

	public void CB_GetFinishReward()
	{
		_ctrl.RP_GetFinishReward();
	}

	private void CallBack_RefreshInfo(GameData_TaskActivity taskActivity, CommonActivityData activityData)
	{
		if (taskActivity == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(taskActivity.items))
		{
			GLMisc.SetActive(uiComponent_rewardItem.gameObject, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiComponent_rewardItem.gameObject, in_enable: false);
			string[] array = taskActivity.items.Split('|');
			if (array.Length != 0)
			{
				string[] array2 = array[0].Split(";");
				if (array2.Length >= 2)
				{
					int.TryParse(array2[0], out var result);
					int.TryParse(array2[1], out var result2);
					GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(result);
					if (itemData != null)
					{
						GLMisc.SetActive(uiComponent_rewardItem.gameObject, in_enable: true);
						uiComponent_rewardItem.RefreshData(itemData, result2, () =>
						{
							CommonUI.ShowCommonItemTips(itemData);
						});
					}
				}
			}
		}
		_deadline = activityData.EndTimestamp;
		RefreshCountDown();
	}

	private void CallBack_RefreshTask(List<TaskData> listTask)
	{
		uiCtrl_taskList.RefreshData(listTask);
	}

	private void CallBack_RefreshTaskData(TaskData taskData)
	{
		uiCtrl_taskList.RefreshData(taskData);
	}

	private void CallBack_RefreshFinishReward(int current, int total, int state)
	{
		uiLabel_prog.text = "(" + current + "/" + total + ")";
		GLMisc.SetActive(uiObj_unreach, state == 0);
		GLMisc.SetActive(uiObj_reachable, state == 1);
		GLMisc.SetActive(uiObj_reached, state == 2);
	}

	private void CallBack_RefreshOneKeyButton(bool active)
	{
		GLMisc.SetSpriteGray(uiSprite_oneKey, !active);
	}

	private void RefreshCountDown()
	{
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
}
