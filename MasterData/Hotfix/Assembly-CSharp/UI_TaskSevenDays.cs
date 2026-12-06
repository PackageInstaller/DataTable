using System;
using System.Collections.Generic;
using App.GameLogic.Controller;
using App.GameLogic.UI.UI_Task;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_TaskSevenDays : UIBase
{
	private enum RewardShowStage
	{
		GotPass,
		Normal,
		Lock
	}

	private static readonly int _MAX_DAYS = 7;

	private static readonly int _MAX_REWARD = 5;

	[Header("任务列表")]
	public UICtrl_TaskList UICtrlTaskList;

	[Header("七日天数")]
	public GameObject[] arrObj_sevenDaysNow = new GameObject[_MAX_DAYS];

	public GameObject[] arrObj_sevenDaysUnlock = new GameObject[_MAX_DAYS];

	public GameObject[] arrObj_sevenDaysPass = new GameObject[_MAX_DAYS];

	[Header("奖励")]
	public GameObject[] arrObj_rewardNow = new GameObject[_MAX_REWARD];

	public GameObject[] arrObj_rewardUnlock = new GameObject[_MAX_REWARD];

	public GameObject[] arrObj_rewardPass = new GameObject[_MAX_REWARD];

	public UI2DSprite uiSprite_prog;

	public UIComponent_item UIComponentItem;

	[Header("红点")]
	public Transform[] trans_sevenDaysBtn = new Transform[_MAX_DAYS];

	private Ctrl_TaskSevenDays _ctrlTask;

	private int _nowDay;

	private int _compDays;

	private List<RewardShowStage> _rewardShowStages;

	private int _mainId;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_DaysTask_SetMainId>(CallBack_SetMainId);
		Singleton<SignalManager>.Get().Subscribe<Signal_DaysTask_InitPage>(CallBack_InitPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Task_GotTaskReward>(CallBack_GotTaskRewards);
		Singleton<SignalManager>.Get().Subscribe<Signal_DaysTask_RefreshDaysInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_SevenDays_RewardGet>(RefreshSevenDaysBtnRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_Task_RefreshNowPage>(CallBack_RefreshNowPage);
		_ctrlTask = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_TaskSevenDays>();
		Singleton<TaskManager>.Get().RefreshTaskData(() =>
		{
			InitSevenDaysData(_ctrlTask.GetTaskData(_mainId));
		});
		RefreshSevenDaysBtnRed();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DaysTask_SetMainId>(CallBack_SetMainId);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DaysTask_InitPage>(CallBack_InitPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task_GotTaskReward>(CallBack_GotTaskRewards);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_DaysTask_RefreshDaysInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_SevenDays_RewardGet>(RefreshSevenDaysBtnRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task_RefreshNowPage>(CallBack_RefreshNowPage);
	}

	public override void ShowUIContent()
	{
		base.ShowUIContent();
		RefreshSevenDaysSelect(_nowDay - 1);
	}

	public void CB_Day1()
	{
		RefreshSevenDaysSelect(0);
	}

	public void CB_Day2()
	{
		RefreshSevenDaysSelect(1);
	}

	public void CB_Day3()
	{
		RefreshSevenDaysSelect(2);
	}

	public void CB_Day4()
	{
		RefreshSevenDaysSelect(3);
	}

	public void CB_Day5()
	{
		RefreshSevenDaysSelect(4);
	}

	public void CB_Day6()
	{
		RefreshSevenDaysSelect(5);
	}

	public void CB_Day7()
	{
		RefreshSevenDaysSelect(6);
	}

	public void CB_GetReward1()
	{
		if (_compDays < 1 || _rewardShowStages.get_Item(0) == RewardShowStage.GotPass)
		{
			ShowTaskReward(1);
		}
		else
		{
			_ctrlTask.RP_GetRewards(1, _mainId);
		}
	}

	public void CB_GetReward2()
	{
		if (_compDays < 2 || _rewardShowStages.get_Item(1) == RewardShowStage.GotPass)
		{
			ShowTaskReward(2);
		}
		else
		{
			_ctrlTask.RP_GetRewards(2, _mainId);
		}
	}

	public void CB_GetReward3()
	{
		if (_compDays < 3 || _rewardShowStages.get_Item(2) == RewardShowStage.GotPass)
		{
			ShowTaskReward(3);
		}
		else
		{
			_ctrlTask.RP_GetRewards(3, _mainId);
		}
	}

	public void CB_GetReward4()
	{
		if (_compDays < 4 || _rewardShowStages.get_Item(3) == RewardShowStage.GotPass)
		{
			ShowTaskReward(4);
		}
		else
		{
			_ctrlTask.RP_GetRewards(4, _mainId);
		}
	}

	public void CB_GetReward5()
	{
		if (_compDays < 5 || _rewardShowStages.get_Item(4) == RewardShowStage.GotPass)
		{
			ShowTaskReward(5);
		}
		else
		{
			_ctrlTask.RP_GetRewards(5, _mainId);
		}
	}

	private void CallBack_InitPage(List<TaskData> taskDatas)
	{
		if (taskDatas.Count != 0)
		{
			UICtrlTaskList.RefreshData(taskDatas.Count);
			UICtrlTaskList.SetListDatas(taskDatas);
		}
	}

	private void CallBack_RefreshNowPage()
	{
		InitSevenDaysData(_ctrlTask.GetTaskData(_mainId));
	}

	private void CallBack_SetMainId(int mainid)
	{
		_mainId = mainid;
	}

	private void CallBack_GotTaskRewards(int in_taskId)
	{
		_ctrlTask.RP_Complete(in_taskId, (ProtoData_Item[] items) =>
		{
			RefreshSevenDaysSelect(_nowDay - 1);
		});
	}

	private void CallBack_RefreshInfo(ProtoData_DaysInfoPost[] post, ProtoData_DaysInfoReward[] reward)
	{
		_compDays = _ctrlTask.GetCompleteDays(post, _mainId);
		uiSprite_prog.fillAmount = (float)_compDays / (float)_MAX_REWARD;
		_rewardShowStages = new List<RewardShowStage>();
		for (int i = 0; i < _MAX_DAYS; i++)
		{
			_rewardShowStages.Add(RewardShowStage.Lock);
			if (_compDays > i)
			{
				_rewardShowStages.set_Item(i, RewardShowStage.Normal);
			}
			if (reward == null)
			{
				continue;
			}
			for (int j = 0; j < reward.Length; j++)
			{
				if (reward[j].mainId == _mainId && reward[j].day == i + 1)
				{
					_rewardShowStages.set_Item(i, RewardShowStage.GotPass);
				}
			}
		}
		RefreshRewardsShow(_rewardShowStages);
		SetReward();
	}

	private void InitSevenDaysData(int startDay)
	{
		_nowDay = startDay;
		_ctrlTask.GetTaskData(_mainId, startDay);
		int num = startDay - 1;
		for (int i = 0; i < arrObj_sevenDaysNow.Length; i++)
		{
			GLMisc.SetActive(arrObj_sevenDaysNow[i], i == num);
			GLMisc.SetActive(arrObj_sevenDaysPass[i], i < num);
			GLMisc.SetActive(arrObj_sevenDaysUnlock[i], i > num);
		}
	}

	private void RefreshSevenDaysSelect(int index)
	{
		if (index < 0)
		{
			return;
		}
		if (arrObj_sevenDaysUnlock[index].activeSelf)
		{
			SystemNotOpenTip();
			return;
		}
		for (int i = 0; i < arrObj_sevenDaysNow.Length; i++)
		{
			GLMisc.SetActive(arrObj_sevenDaysNow[i], i == index);
			GLMisc.SetActive(arrObj_sevenDaysPass[i], i != index);
		}
		Singleton<TaskManager>.Get().RefreshTaskData(() =>
		{
			_ctrlTask.GetTaskData(_mainId, index + 1);
			_nowDay = index + 1;
		});
	}

	private void RefreshRewardsShow(List<RewardShowStage> rewardShow)
	{
		for (int i = 0; i < arrObj_rewardUnlock.Length; i++)
		{
			GLMisc.SetActive(arrObj_rewardUnlock[i], rewardShow.get_Item(i) == RewardShowStage.Lock);
			GLMisc.SetActive(arrObj_rewardNow[i], rewardShow.get_Item(i) == RewardShowStage.Normal);
			GLMisc.SetActive(arrObj_rewardPass[i], rewardShow.get_Item(i) == RewardShowStage.GotPass);
		}
	}

	private void ShowTaskReward(int nowDay)
	{
		string taskDaysItemRewards = Singleton<TaskManager>.Get().GetTaskDaysItemRewards(_mainId, nowDay);
		if (!string.IsNullOrEmpty(taskDaysItemRewards))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ItemDetail });
			Singleton<SignalManager>.Get().Find<Signal_Flush_ShowMayGetItems>()?.Invoke(taskDaysItemRewards);
		}
	}

	private void SetReward()
	{
		string taskDaysItemRewards = Singleton<TaskManager>.Get().GetTaskDaysItemRewards(_mainId, 5);
		if (taskDaysItemRewards != null)
		{
			int id = Convert.ToInt32(taskDaysItemRewards.Split(';')[0]);
			int count = Convert.ToInt32(taskDaysItemRewards.Split(';')[1]);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(id);
			UIComponentItem.RefreshData(data);
			UIComponentItem.RefreshCount(count);
		}
	}

	private void RefreshSevenDaysBtnRed()
	{
		for (int i = 0; i < trans_sevenDaysBtn.Length; i++)
		{
			bool active = Singleton<RedManager>.Get().CheckSevenDaysDailyTaskCompleted(_mainId, i + 1);
			GLMisc.SetRedPoint(trans_sevenDaysBtn[i], active, 110, 60);
		}
	}
}
