using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_ActivityCharacterTaskSup : UIBase
{
	[Header("页面节点")]
	public UIWidget uiWidget_daily;

	public UIWidget uiWidget_achievement;

	[Header("倒计时")]
	public UILabel uiLabel_rest;

	[Header("每日任务列表")]
	public UICtrl_ActivityTaskList uiCtrl_dailyTaskList;

	[Header("成就列表")]
	public UICtrl_ActivityTaskList uiCtrl_achievementList;

	[Header("最终奖励")]
	public UILabel uiLabel_prog;

	public UIComponent_RewardItem uiComponent_rewardItem;

	public GameObject uiObj_unreach;

	public GameObject uiObj_reachable;

	public GameObject uiObj_reached;

	[Header("每日任务进度")]
	public UILabel uiLabel_period;

	public UI2DSprite uiSprite_period;

	public ActivityProgButton[] arrActBtn_daily = new ActivityProgButton[5];

	[Header("成就阶段")]
	public ActivityStageButton[] arrActBtn_stage = new ActivityStageButton[3];

	[Header("一键领取")]
	public UI2DSprite uiSprite_oneKey;

	[Header("切换按钮")]
	public DEffect_Toggle deToggle_page;

	[Header("红点")]
	public Transform trans_dailyRed;

	public Transform trans_achievementRed;

	private long _deadline;

	private Ctrl_ActivityCharacterTaskSup _ctrl;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshDailyInfo>(CallBack_RefreshDailyInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshAchievementInfo>(CallBack_RefreshAchievementInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshDailyList>(CallBack_RefreshDailyList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshAchievementList>(CallBack_RefreshAchievementList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshDailyProg>(CallBack_RefreshDailyProg);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Task_InitAchievementStage>(CallBack_InitAchievementStage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshAchievementStageSelect>(CallBack_SelectAchievementStage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshFinishReward>(CallBack_RefreshFinishReward);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshOneKeyButton>(CallBack_RefreshOneKeyButton);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_DailyTaskRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_ActivityCharacterSup_AchievementRed>(CallBack_RefreshAchievementRed);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterTaskSup>();
		uiLabel_prog.text = "(--/--)";
		GLMisc.SetActive(uiObj_unreach, in_enable: true);
		GLMisc.SetActive(uiObj_reachable, in_enable: false);
		GLMisc.SetActive(uiObj_reached, in_enable: false);
		GLMisc.SetSpriteGray(uiSprite_oneKey, in_gray: true);
		uiWidget_daily.alpha = 1f;
		uiWidget_achievement.alpha = 0f;
		deToggle_page.SwitchTo(0, null, noSlideAnim: true);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
		CallBack_RefreshTaskRed();
		CallBack_RefreshAchievementRed();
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

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		_ctrl.RP_BackRefreshUI();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshDailyInfo>(CallBack_RefreshDailyInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshAchievementInfo>(CallBack_RefreshAchievementInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshDailyList>(CallBack_RefreshDailyList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshAchievementList>(CallBack_RefreshAchievementList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshDailyProg>(CallBack_RefreshDailyProg);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Task_InitAchievementStage>(CallBack_InitAchievementStage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshAchievementStageSelect>(CallBack_SelectAchievementStage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshFinishReward>(CallBack_RefreshFinishReward);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityCharacterSup_Task_RefreshOneKeyButton>(CallBack_RefreshOneKeyButton);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_DailyTaskRed>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_ActivityCharacterSup_AchievementRed>(CallBack_RefreshAchievementRed);
	}

	public void CB_GetAllReward()
	{
		_ctrl.RP_GetAllReward();
	}

	public void CB_GetFinishReward()
	{
		_ctrl.RP_GetFinishReward();
	}

	public void CB_SwitchDaily()
	{
		uiWidget_daily.alpha = 1f;
		uiWidget_achievement.alpha = 0f;
		deToggle_page.SwitchTo(0);
		_ctrl.RP_SwitchDailyTask();
	}

	public void CB_SwitchAchievement()
	{
		uiWidget_daily.alpha = 0f;
		uiWidget_achievement.alpha = 1f;
		deToggle_page.SwitchTo(1);
		_ctrl.RP_SwitchAchievement();
	}

	private void CallBack_RefreshDailyInfo(List<GameData_ActivityTaskScore> listTaskScore, CommonActivityData activityData)
	{
		if (listTaskScore != null)
		{
			for (int i = 0; i < arrActBtn_daily.Length; i++)
			{
				if (i < listTaskScore.Count)
				{
					arrActBtn_daily[i].Init(listTaskScore.get_Item(i));
					GLMisc.SetActive(arrActBtn_daily[i].gameObject, in_enable: true);
				}
				else
				{
					GLMisc.SetActive(arrActBtn_daily[i].gameObject, in_enable: false);
				}
			}
		}
		if (activityData != null)
		{
			_deadline = activityData.EndTimestamp;
		}
		RefreshCountDown();
	}

	private void CallBack_RefreshAchievementInfo(GameData_TaskActivity taskActivity, CommonActivityData activityData)
	{
		if (taskActivity != null)
		{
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
		}
		if (activityData != null)
		{
			_deadline = activityData.EndTimestamp;
		}
		RefreshCountDown();
	}

	private void CallBack_RefreshDailyList(List<TaskData> listTask)
	{
		uiCtrl_dailyTaskList.RefreshActDailyTaskData(listTask);
	}

	private void CallBack_RefreshAchievementList(List<TaskData> listTask)
	{
		uiCtrl_achievementList.RefreshActAchievementData(listTask);
	}

	private void CallBack_RefreshDailyProg(int current, int total, List<int> listGot)
	{
		current = Math.Min(current, total);
		uiLabel_period.text = current.ToString();
		uiSprite_period.fillAmount = (float)current / (float)total;
		for (int i = 0; i < arrActBtn_daily.Length; i++)
		{
			if (current >= arrActBtn_daily[i].Score)
			{
				if (listGot.Contains(arrActBtn_daily[i].ID))
				{
					arrActBtn_daily[i].ChangeState(2);
				}
				else
				{
					arrActBtn_daily[i].ChangeState(1);
				}
			}
			else
			{
				arrActBtn_daily[i].ChangeState(0);
			}
		}
	}

	private void CallBack_InitAchievementStage(List<GameData_TaskActivity> listStage)
	{
		for (int i = 0; i < arrActBtn_stage.Length; i++)
		{
			if (i < listStage.Count)
			{
				arrActBtn_stage[i].Init(listStage.get_Item(i));
			}
		}
	}

	private void CallBack_SelectAchievementStage(int stage)
	{
		for (int i = 0; i < arrActBtn_stage.Length; i++)
		{
			arrActBtn_stage[i].RefreshState(stage);
		}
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

	private void CallBack_RefreshTaskRed()
	{
		bool active = Singleton<RedManager>.Get().CheckActivityCharacterDailyTaskRed();
		GLMisc.SetRedPoint(trans_dailyRed, active);
	}

	private void CallBack_RefreshAchievementRed()
	{
		bool active = Singleton<RedManager>.Get().CheckActivityCharacterAchievementAllRed();
		GLMisc.SetRedPoint(trans_achievementRed, active);
		for (int i = 0; i < arrActBtn_stage.Length; i++)
		{
			arrActBtn_stage[i].RefreshRed();
		}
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
