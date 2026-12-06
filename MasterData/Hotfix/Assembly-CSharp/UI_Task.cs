using System;
using System.Collections.Generic;
using App.GameLogic.UI.UI_Task;
using DG.Tweening;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_Task : UIBase
{
	[Header("通用")]
	public DEffect_ToggleExt toggleGroup;

	public UI2DSprite sprite_complete;

	public UILabel uiLabel_currentVC;

	public UI2DSprite uiSprite_progLine;

	public GameObject uiObj_commonBtn;

	[Header("每日任务")]
	public GameObject uiObj_dayNode;

	public UICtrl_TaskList UICtrlTaskListDay;

	public Transform day_activationBtnsParent;

	[Header("每周任务")]
	public GameObject uiObj_weekNode;

	public UICtrl_TaskList UICtrlTaskListWeek;

	public Transform week_activationBtnsParent;

	[Header("新手任务分页")]
	public NewPlayerTaskPage newPlayerTaskPage;

	[Header("主线任务")]
	public MainLineTaskPage mainLineTaskPage;

	[Header("日常与周常活跃度节点")]
	public UIWidget uiWidget_AcProg;

	[Header("小红点")]
	public Transform trans_NewPlayerTask;

	public Transform trans_DailyTask;

	public Transform trans_WeekTask;

	public Transform trans_MainLine;

	private Ctrl_Task _ctrlTask;

	private TaskPageType _taskPageType;

	private List<TaskPageType> toggleTypeList;

	private List<int> canGetScoreReward = new List<int>();

	private bool _backNeedRefresh;

	private List<TaskPageType> _dataRefreshedPage = new List<TaskPageType>();

	public override void Init()
	{
		base.Init();
		_backNeedRefresh = false;
		Singleton<SignalManager>.Get().Subscribe<Signal_Task_InitPageData>(CallBack_InitPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Task_Refresh_AC>(RefreshAcData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Task_GotTaskReward>(CallBack_GotTaskRewards);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Task_CanComplete>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Task_RewardCanGet>(CallBack_RefreshTaskRed);
		uiWidget_AcProg.alpha = 0f;
		_ctrlTask = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>();
		if (_ctrlTask.IsNewPlayerOpen())
		{
			_taskPageType = TaskPageType.TaskNewPlayer;
		}
		else if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.TaskDay))
		{
			_taskPageType = TaskPageType.TaskDay;
		}
		else if (Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.TaskWeek))
		{
			_taskPageType = TaskPageType.TaskWeek;
		}
		else
		{
			_taskPageType = TaskPageType.TaskActivity;
		}
		RefreshAcData();
		InitToggle();
		InitView(_taskPageType, refreshTask: true);
		CallBack_RefreshTaskRed();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task_InitPageData>(CallBack_InitPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task_Refresh_AC>(RefreshAcData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Task_GotTaskReward>(CallBack_GotTaskRewards);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Task_CanComplete>(CallBack_RefreshTaskRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Task_RewardCanGet>(CallBack_RefreshTaskRed);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Task", PrefabName);
	}

	private void InitView(TaskPageType taskPageType, bool refreshTask = false)
	{
		_ctrlTask.RP_InitPage(taskPageType, !_dataRefreshedPage.Contains(taskPageType) | refreshTask);
		if (!_dataRefreshedPage.Contains(taskPageType))
		{
			_dataRefreshedPage.Add(taskPageType);
		}
	}

	private void CallBack_InitPage(TaskPageType taskPageType, List<TaskData> listTaskDatas)
	{
		_taskPageType = taskPageType;
		GLMisc.SetActive(uiObj_dayNode, taskPageType == TaskPageType.TaskDay);
		GLMisc.SetActive(uiObj_weekNode, taskPageType == TaskPageType.TaskWeek);
		GLMisc.SetActive(newPlayerTaskPage.gameObject, taskPageType == TaskPageType.TaskNewPlayer);
		GLMisc.SetActive(mainLineTaskPage.gameObject, taskPageType == TaskPageType.TaskActivity);
		RefreshToggle();
		RefreshPageData(listTaskDatas);
		ShowAc();
	}

	private void InitToggle()
	{
		toggleTypeList = new List<TaskPageType>();
		Transform child = GLMisc.GetChild(toggleGroup.parent.transform, "New");
		bool flag = _ctrlTask.IsNewPlayerOpen();
		if (child.gameObject.activeSelf != flag)
		{
			GLMisc.SetActive(child, flag);
		}
		if (flag)
		{
			toggleTypeList.Add(TaskPageType.TaskNewPlayer);
		}
		toggleTypeList.Add(TaskPageType.TaskDay);
		toggleTypeList.Add(TaskPageType.TaskWeek);
		toggleTypeList.Add(TaskPageType.TaskActivity);
		toggleGroup.Init();
		RefreshToggle();
	}

	private void RefreshToggle()
	{
		int index = toggleTypeList.IndexOf(_taskPageType);
		toggleGroup.SwitchTo(index);
	}

	private void RefreshPageData(List<TaskData> listTaskDatas)
	{
		if (_taskPageType == TaskPageType.TaskDay)
		{
			if (listTaskDatas != null)
			{
				UICtrlTaskListDay.RefreshData(listTaskDatas.Count);
				UICtrlTaskListDay.SetListDatas(listTaskDatas);
				GLMisc.SetActive(UICtrlTaskListDay.gameObject, in_enable: false);
			}
		}
		else if (_taskPageType == TaskPageType.TaskWeek)
		{
			if (listTaskDatas != null)
			{
				UICtrlTaskListWeek.RefreshData(listTaskDatas.Count, isDay: false);
				UICtrlTaskListWeek.SetListDatas(listTaskDatas);
				GLMisc.SetActive(UICtrlTaskListWeek.gameObject, in_enable: false);
			}
		}
		else if (_taskPageType == TaskPageType.TaskNewPlayer)
		{
			newPlayerTaskPage.Reset();
			newPlayerTaskPage.Refresh();
		}
		else if (_taskPageType == TaskPageType.TaskActivity)
		{
			mainLineTaskPage.Reset();
			mainLineTaskPage.Refresh();
		}
	}

	private void CallBack_GotTaskRewards(int in_acquireId)
	{
		_ctrlTask.RP_Complete(new List<int> { in_acquireId }, _taskPageType);
	}

	private void ShowAc()
	{
		if (_taskPageType == TaskPageType.TaskDay || _taskPageType == TaskPageType.TaskWeek)
		{
			GLMisc.SetActive(uiWidget_AcProg.gameObject, in_enable: true);
			uiWidget_AcProg.alpha = 0f;
			DOTween.To(() => uiWidget_AcProg.alpha, (float a) =>
			{
				uiWidget_AcProg.alpha = a;
			}, 1f, 0.5f);
			RefreshAcData();
		}
		else
		{
			GLMisc.SetActive(uiWidget_AcProg.gameObject, in_enable: false);
		}
	}

	private void RefreshAcData()
	{
		EveryDayTaskManager everyDayTaskManager = Singleton<EveryDayTaskManager>.Get();
		List<int> list;
		ActivationButton[] componentsInChildren;
		int num;
		if (_taskPageType == TaskPageType.TaskDay)
		{
			list = everyDayTaskManager.ActiveScoreRewardInfo;
			num = everyDayTaskManager.NowActiveScore;
			componentsInChildren = day_activationBtnsParent.GetComponentsInChildren<ActivationButton>(includeInactive: true);
		}
		else
		{
			list = everyDayTaskManager.AllCompleteRewardInfo7day;
			num = everyDayTaskManager.NowWeekScore;
			componentsInChildren = week_activationBtnsParent.GetComponentsInChildren<ActivationButton>(includeInactive: true);
		}
		canGetScoreReward.Clear();
		int num2 = 0;
		ActivationButton[] array = componentsInChildren;
		foreach (ActivationButton activationButton in array)
		{
			activationButton.Init();
			if (list.IndexOf(activationButton.Score) > -1)
			{
				activationButton.ChangeState(AcStage.Lock, _taskPageType);
			}
			else if (num >= activationButton.Score)
			{
				activationButton.ChangeState(AcStage.Select, _taskPageType);
				canGetScoreReward.Add(activationButton.Score);
			}
			else
			{
				activationButton.ChangeState(AcStage.Normal, _taskPageType);
			}
			num2 = Math.Max(activationButton.Score, num2);
		}
		num = Math.Min(num2, num);
		uiLabel_currentVC.text = num.ToString();
		uiSprite_progLine.fillAmount = (float)num / (float)num2;
		bool flag = list.Count == componentsInChildren.Length;
		GLMisc.SetActive(sprite_complete.gameObject, flag);
		GLMisc.SetActive(UICtrlTaskListDay.gameObject, !flag);
		GLMisc.SetActive(UICtrlTaskListWeek.gameObject, !flag);
		RefreshGetBtnState(flag);
	}

	public void RefreshGetBtnState(bool force_disable = false)
	{
		GLMisc.SetActive(uiObj_commonBtn, in_enable: true);
		bool flag = false;
		if (force_disable)
		{
			flag = true;
		}
		else if (_taskPageType == TaskPageType.TaskNewPlayer)
		{
			flag = !newPlayerTaskPage.HasRewradCanGet();
		}
		else if (_taskPageType == TaskPageType.TaskDay)
		{
			flag = UICtrlTaskListDay.GetCompleteTask().Count == 0 && canGetScoreReward.Count == 0;
		}
		else if (_taskPageType == TaskPageType.TaskWeek)
		{
			flag = UICtrlTaskListWeek.GetCompleteTask().Count == 0 && canGetScoreReward.Count == 0;
		}
		else if (_taskPageType == TaskPageType.TaskActivity)
		{
			flag = !mainLineTaskPage.HasRewradCanGet();
		}
		GLMisc.AddButtonListener(uiObj_commonBtn.transform, flag ? new EventDelegate.Callback(GetAllTip) : new EventDelegate.Callback(CB_ClickAllGet));
		GLMisc.SetSpriteGray(uiObj_commonBtn, flag);
	}

	private void CallBack_RefreshTaskRed()
	{
		bool active = Singleton<RedManager>.Get().CheckDailyTaskRed();
		GLMisc.SetRedPoint(trans_DailyTask, active);
		bool active2 = Singleton<RedManager>.Get().CheckWeekTaskRed();
		GLMisc.SetRedPoint(trans_WeekTask, active2);
		GLMisc.SetRedPoint(trans_NewPlayerTask, Singleton<RedManager>.Get().HaveActivityRed(EnumActivitySubType.Guide));
		GLMisc.SetRedPoint(trans_MainLine, Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.TaskMainLine) && Singleton<RedManager>.Get().HaveActivityRed(EnumActivitySubType.MainLine));
	}

	public void CB_ClickNewPlayer()
	{
		if (_taskPageType != TaskPageType.TaskNewPlayer)
		{
			InitView(TaskPageType.TaskNewPlayer);
		}
	}

	public void CB_ClickTask()
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.TaskDay))
		{
			SystemNotOpenTip();
		}
		else if (_taskPageType != TaskPageType.TaskDay)
		{
			InitView(TaskPageType.TaskDay);
		}
	}

	public void CB_ClickWeek()
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.TaskWeek))
		{
			SystemNotOpenTip();
		}
		else if (_taskPageType != TaskPageType.TaskWeek)
		{
			InitView(TaskPageType.TaskWeek);
		}
	}

	public void CB_ClickMainLine()
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.TaskMainLine))
		{
			SystemNotOpenTip();
		}
		else if (_taskPageType != TaskPageType.TaskActivity)
		{
			InitView(TaskPageType.TaskActivity);
		}
	}

	private void GetAllTip()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			Localization.Get("UI_Task_Tip1"),
			string.Empty
		});
	}

	public void CB_ClickAllGet()
	{
		TaskPageType taskPageType = _taskPageType;
		List<int> list = taskPageType switch
		{
			TaskPageType.TaskDay => UICtrlTaskListDay.GetCompleteTask(), 
			TaskPageType.TaskWeek => UICtrlTaskListWeek.GetCompleteTask(), 
			TaskPageType.TaskNewPlayer => newPlayerTaskPage.DListTaskList.CompleteList, 
			TaskPageType.TaskActivity => mainLineTaskPage.DListTaskList.CompleteList, 
			_ => new List<int>(), 
		};
		if (list.Count != 0)
		{
			_ctrlTask.RP_Complete(list, _taskPageType);
		}
		else if (_taskPageType == TaskPageType.TaskNewPlayer)
		{
			newPlayerTaskPage.CB_GetStageReward();
		}
		else if (_taskPageType == TaskPageType.TaskActivity)
		{
			mainLineTaskPage.CB_GetStageReward();
		}
		else if (canGetScoreReward.Count > 0)
		{
			_ctrlTask.RP_GotAcReward(0, taskPageType);
		}
	}

	public override void HideUIContent()
	{
		base.HideUIContent();
		_backNeedRefresh = true;
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		if (_backNeedRefresh)
		{
			InitView(_taskPageType, refreshTask: true);
			_backNeedRefresh = false;
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
