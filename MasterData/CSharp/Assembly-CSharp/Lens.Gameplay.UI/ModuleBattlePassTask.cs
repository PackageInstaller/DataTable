using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleBattlePassTask : UIModule
{
	private const string CUR_SELECTED_TASK_TYPE = "curSelectedTaskType";

	private const string ON_SELECT_TASK_TYPE = "onSelectTaskType";

	private const string ON_CLICK_GET_ALL = "onClickGetAll";

	private const string ACTIVE_GET_ALL_BTN = "activeGetAllBtn";

	private const string TXT_BUY_PREMIUM_DESC = "txtBuyPremiumDesc";

	private const string TXT_BUY_PREMIUM = "txtBuyPremium";

	private const string ACTIVE_BUY_PREMIUM_DESC = "activeBuyPremiumDesc";

	private const string ACTIVE_BUY_PREMIUM_BTN = "activeBuyPremiumBtn";

	private const string TXT_GET_ALL = "txtGetAll";

	private const string ON_CLICK_UPGRADE = "onClickUpgrade";

	private LTabGroupBinderWrapInt m_curSelectedTaskType;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectTaskType;

	private LButtonBinderWrap<UnityAction> m_onClickGetAll;

	private GameObjectBinderWrapBool m_activeGetAllBtn;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuyPremiumDesc;

	private LTextMeshProUGUIBinderWrap<string> m_txtBuyPremium;

	private GameObjectBinderWrapBool m_activeBuyPremiumDesc;

	private GameObjectBinderWrapBool m_activeBuyPremiumBtn;

	private LTextMeshProUGUIBinderWrap<string> m_txtGetAll;

	private LButtonBinderWrap<UnityAction> m_onClickUpgrade;

	private const string GRID_ANIM_TASK = "gridAnimTask";

	private const string RECT_CONTENT = "rectContent";

	private const string RECT_RED_DOT = "rectRedDot";

	private const string TASK_TABLE_VIEW = "taskTableView";

	private const string LIST_TYPE_TAB = "listTypeTab";

	private const string NAV_MGR = "navMgr";

	private const string INPUT_ACTION_MGR = "inputActionMgr";

	private LGridAnim m_gridAnimTask;

	private RectTransform m_rectContent;

	private RectTransform m_rectRedDot;

	private LTableView m_taskTableView;

	private LList m_listTypeTab;

	private UINavigationBinding m_navMgr;

	private UIInputActionBinding m_inputActionMgr;

	private TableComponent<CellBattlePassTaskTypeTab> m_tableTypeTab;

	private TableComponent<CellBattlePassTask> m_tableTask;

	private int m_curTaskType = 1;

	private List<int> m_cacheTaskIds = new List<int>();

	private TimerComponent timerComp;

	private bool bPlayGridAnim;

	private const string NAV_AREA_TASK_LIST = "AreaTaskList";

	private const string BOTTOM_GROUP_TASK_LIST = "GroupTaskList";

	private const string BOTTOM_GROUP_TASK_ITEM = "GroupTaskItem";

	private BattlePassStore store => StoreManager.GetStore<BattlePassStore>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_gridAnimTask = bind.GetComponent<LGridAnim>("gridAnimTask");
		m_rectContent = bind.GetComponent<RectTransform>("rectContent");
		m_rectRedDot = bind.GetComponent<RectTransform>("rectRedDot");
		m_taskTableView = bind.GetComponent<LTableView>("taskTableView");
		m_listTypeTab = bind.GetComponent<LList>("listTypeTab");
		m_navMgr = bind.GetComponent<UINavigationBinding>("navMgr");
		m_inputActionMgr = bind.GetComponent<UIInputActionBinding>("inputActionMgr");
		m_curSelectedTaskType = new LTabGroupBinderWrapInt("curSelectedTaskType", bind);
		m_onSelectTaskType = new LTabGroupBinderWrap<UnityAction<int>>("onSelectTaskType", bind);
		m_onClickGetAll = new LButtonBinderWrap<UnityAction>("onClickGetAll", bind);
		m_activeGetAllBtn = new GameObjectBinderWrapBool("activeGetAllBtn", bind);
		m_txtBuyPremiumDesc = new LTextMeshProUGUIBinderWrap<string>("txtBuyPremiumDesc", bind);
		m_txtBuyPremium = new LTextMeshProUGUIBinderWrap<string>("txtBuyPremium", bind);
		m_activeBuyPremiumDesc = new GameObjectBinderWrapBool("activeBuyPremiumDesc", bind);
		m_activeBuyPremiumBtn = new GameObjectBinderWrapBool("activeBuyPremiumBtn", bind);
		m_txtGetAll = new LTextMeshProUGUIBinderWrap<string>("txtGetAll", bind);
		m_onClickUpgrade = new LButtonBinderWrap<UnityAction>("onClickUpgrade", bind);
	}

	public override void Created()
	{
		m_tableTypeTab = AddComponent<TableComponent<CellBattlePassTaskTypeTab>>();
		LList listTypeTab = m_listTypeTab;
		listTypeTab.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listTypeTab.onAddHandler, new Action<GameObject, int, bool>(OnList_AddTypeTab));
		timerComp = AddComponent<TimerComponent>();
		m_tableTask = AddComponent<TableComponent<CellBattlePassTask>>();
		LTableView taskTableView = m_taskTableView;
		taskTableView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(taskTableView.cellOnUseDelegate, new CellOnUseDelegate(OnListView_Generate));
		LTableView taskTableView2 = m_taskTableView;
		taskTableView2.cellOnUnuseDelegate = (CellOnUnUseDelegate)Delegate.Combine(taskTableView2.cellOnUnuseDelegate, new CellOnUnUseDelegate(OnListView_Release));
		LTableView taskTableView3 = m_taskTableView;
		taskTableView3.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(taskTableView3.refreshCellsFinish, new RefreshCellsFinish(OnTaskRefreshFinished));
		m_onSelectTaskType.Add = OnSelectTaskType;
		m_onClickGetAll.Add = OnClickGetAllRewards;
		m_onClickUpgrade.Add = OnClickBuyPremium;
		m_txtBuyPremiumDesc.Value = TDWordsTable.GetValue("ui_battlepass_unlock_desc");
		m_txtGetAll.Value = TDWordsTable.GetValue("ui_battlepass_allclaim");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RegisterEvents();
		RegisterShortcut();
		SetBottomShortcut(isItem: false);
		timerComp.AddTimer("BuyPremiumTimer", OnTimerCallback, 1f);
		string taskRootSubRedDotName = store.GetTaskRootSubRedDotName();
		AzurWorld.RedDotMgr.BindRedDotRenderer(taskRootSubRedDotName, m_rectRedDot.gameObject);
	}

	public override void OnClose()
	{
		UnRegisterEvents();
		UnregisterShortcut();
		timerComp.ClearTimer();
		string taskRootSubRedDotName = store.GetTaskRootSubRedDotName();
		AzurWorld.RedDotMgr.UnBindRedDotRenderer(taskRootSubRedDotName);
		base.OnClose();
	}

	private void RegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.RefreshTasks, OnTaskRefresh);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.TaskInfoUpdate, OnTaskInfoUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.PremiumStateUpdate, OnBuyPremiumStateUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Listen(EBattlePassStoreEvent.LevelUpdate, OnLevelUpdate);
	}

	private void UnRegisterEvents()
	{
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.RefreshTasks, OnTaskRefresh);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.TaskInfoUpdate, OnTaskInfoUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.PremiumStateUpdate, OnBuyPremiumStateUpdate);
		EventAdapter<EBattlePassStoreEvent>.instance.Cancel(EBattlePassStoreEvent.LevelUpdate, OnLevelUpdate);
	}

	public void RefreshView()
	{
		RefreshTaskTypeTabList();
		int defaultSelectTaskType = GetDefaultSelectTaskType();
		bool flag = m_curSelectedTaskType.Value == defaultSelectTaskType;
		m_curSelectedTaskType.Value = defaultSelectTaskType;
		if (flag)
		{
			OnSelectTaskType(defaultSelectTaskType);
		}
		UpdateGetAllShowState();
		UpdateBuyPremiumBtn();
		UpdateBuyStateText();
	}

	private void RefreshTaskTypeTabList()
	{
		List<int> taskTypes = store.GetTaskTypes();
		m_listTypeTab.totalCount = taskTypes.Count;
		m_listTypeTab.ReloadData();
	}

	private void OnList_AddTypeTab(GameObject go, int index, bool isAnim)
	{
		CellBattlePassTaskTypeTab cellBattlePassTaskTypeTab = m_tableTypeTab.Spawn(go, index);
		m_listTypeTab.SetTableComponent(bAdd: true, index, cellBattlePassTaskTypeTab);
		int taskType = store.GetTaskTypes().get_Item(index);
		cellBattlePassTaskTypeTab.InitData(taskType);
	}

	private void OnSelectTaskType(int taskType)
	{
		m_curTaskType = taskType;
		RefreshTaskList(taskType);
	}

	private void RefreshTaskList(int taskType)
	{
		m_cacheTaskIds.Clear();
		List<int> taskIdsByType = store.GetTaskIdsByType(taskType);
		if (taskIdsByType != null)
		{
			m_cacheTaskIds.AddRange(taskIdsByType);
		}
		m_cacheTaskIds.Sort(SortTaskIdList);
		bPlayGridAnim = true;
		m_taskTableView.totalCount = m_cacheTaskIds.Count;
		m_taskTableView.ReloadData();
		m_rectContent.SetAnchoredPosition(0f, 0f);
	}

	private void UpdateGetAllShowState()
	{
		bool flag = store.IsMaxLevel();
		m_activeGetAllBtn.Value = !flag && store.IsAnyTaskRewardable();
	}

	private void OnListView_Generate(LTableViewCell cell, bool isStart, bool isReload)
	{
		CellBattlePassTask cellBattlePassTask = m_tableTask.Spawn(cell.gameObject);
		int data = m_cacheTaskIds.get_Item(cell.id);
		cellBattlePassTask.SetData(data);
		m_taskTableView.SetTableComponent(bAdd: true, cell.id, cellBattlePassTask);
	}

	private void OnListView_Release(LTableViewCell cell)
	{
		m_taskTableView.SetTableComponent(bAdd: false, cell.id);
	}

	private void OnTaskRefreshFinished()
	{
		if (!bPlayGridAnim)
		{
			return;
		}
		bPlayGridAnim = false;
		float num = m_gridAnimTask.globalDelay;
		float cellDelay = m_gridAnimTask.cellDelay;
		for (int i = 0; i < m_cacheTaskIds.Count; i++)
		{
			UIModule cSharpItemById = m_taskTableView.GetCSharpItemById(i);
			if (cSharpItemById != null && cSharpItemById is CellBattlePassTask)
			{
				(cSharpItemById as CellBattlePassTask).RefreshPlayAnim(num);
				num += cellDelay;
			}
		}
	}

	private void OnTaskRefresh(EBattlePassStoreEvent id, VarList args)
	{
		RefreshTaskList(m_curTaskType);
	}

	private void OnTaskInfoUpdate(EBattlePassStoreEvent id, VarList args)
	{
		UpdateGetAllShowState();
		RefreshTaskList(m_curTaskType);
	}

	private void OnBuyPremiumStateUpdate(EBattlePassStoreEvent id, VarList args)
	{
		UpdateBuyStateText();
	}

	private void OnLevelUpdate(EBattlePassStoreEvent id, VarList args)
	{
		if (store.IsMaxLevel())
		{
			UpdateGetAllShowState();
		}
	}

	private int SortTaskIdList(int taskIdA, int taskIdB)
	{
		BattlePassTaskInfo taskInfo = store.GetTaskInfo(taskIdA);
		BattlePassTaskInfo taskInfo2 = store.GetTaskInfo(taskIdB);
		if (taskInfo.state == taskInfo2.state)
		{
			return taskIdA.CompareTo(taskIdB);
		}
		int taskStateValue = GetTaskStateValue(taskInfo.state);
		int taskStateValue2 = GetTaskStateValue(taskInfo2.state);
		return -taskStateValue.CompareTo(taskStateValue2);
	}

	private int GetTaskStateValue(BattlePassTaskInfo.TaskState state)
	{
		int result = 1;
		switch (state)
		{
		case BattlePassTaskInfo.TaskState.Finish:
			result = 3;
			break;
		case BattlePassTaskInfo.TaskState.Begin:
			result = 2;
			break;
		case BattlePassTaskInfo.TaskState.Reward:
			result = 0;
			break;
		}
		return result;
	}

	private int GetDefaultSelectTaskType()
	{
		int num = -1;
		string taskTypeRedDotName = store.GetTaskTypeRedDotName(1);
		if (AzurWorld.RedDotMgr.GetRedDotState(taskTypeRedDotName))
		{
			num = 1;
		}
		else if (AzurWorld.RedDotMgr.GetRedDotState(store.GetTaskTypeRedDotName(2)))
		{
			num = 2;
		}
		else if (AzurWorld.RedDotMgr.GetRedDotState(store.GetTaskTypeRedDotName(3)))
		{
			num = 3;
		}
		if (num == -1)
		{
			if (CheckTypeHasInProgressTask(1))
			{
				num = 1;
			}
			else if (CheckTypeHasInProgressTask(2))
			{
				num = 2;
			}
			else if (CheckTypeHasInProgressTask(3))
			{
				num = 3;
			}
		}
		if (num == -1)
		{
			num = 1;
		}
		return num;
	}

	private bool CheckTypeHasInProgressTask(int type)
	{
		foreach (int item in store.GetTaskIdsByType(type))
		{
			if (store.IsTaskInProgress(item))
			{
				return true;
			}
		}
		return false;
	}

	private void OnClickGetAllRewards()
	{
		if (store.IsAnyTaskWeeklyExpLimit())
		{
			PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
			pageCommonTipParams.txtContent = TDWordsTable.GetValue("tips_battlepass_exp_max");
			pageCommonTipParams.confirmCallback = () =>
			{
				store.ReqGetAllTask();
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		else
		{
			store.ReqGetAllTask();
		}
	}

	private void OnClickBuyPremium()
	{
		if (store.IsBuyPremiumTimeBeforeLimit())
		{
			UIManager.Open("pageBattlePassBuyPremium");
		}
	}

	private void UpdateBuyStateText()
	{
		if (store.HasBuyPremium())
		{
			m_activeBuyPremiumDesc.Value = false;
			if (store.HasBuyPremiumPro())
			{
				m_txtBuyPremium.Value = TDWordsTable.GetValue("ui_battlepass_already_unlock_luxury");
			}
			else
			{
				m_txtBuyPremium.Value = TDWordsTable.GetValue("ui_battlepass_unlock_luxury");
			}
		}
		else
		{
			m_activeBuyPremiumDesc.Value = true;
			m_txtBuyPremium.Value = TDWordsTable.GetValue("ui_battlepass_unlock_advanced");
		}
	}

	private void UpdateBuyPremiumBtn()
	{
		bool value = store.IsBuyPremiumTimeBeforeLimit();
		m_activeBuyPremiumBtn.Value = value;
	}

	private void OnTimerCallback(float delta)
	{
		UpdateBuyPremiumBtn();
	}

	public bool OnPageEscGamepad()
	{
		if ((bool)m_navMgr && m_navMgr.navigationEnabled)
		{
			m_navMgr.navigationEnabled = false;
			SetBottomShortcut(isItem: false);
			return true;
		}
		return false;
	}

	private void OnGamepadFocusOnRewardList(bool isPress)
	{
		if (UIManager.GetTopPage(EUIGroup.Stack) == parent as Page && (bool)m_navMgr && !m_navMgr.navigationEnabled)
		{
			m_navMgr.navigationEnabled = true;
			m_navMgr.DisableAllArea(shouldCleanCachedSelected: true);
			m_navMgr.SelectArea("AreaTaskList");
			SetBottomShortcut(isItem: true);
		}
	}

	private void RegisterShortcut()
	{
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_R3, OnGamepadFocusOnRewardList);
	}

	private void UnregisterShortcut()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_R3, OnGamepadFocusOnRewardList);
	}

	public void SetBottomShortcut(bool isItem)
	{
		string changeGroupName = (isItem ? "GroupTaskItem" : "GroupTaskList");
		BottomGamepadCutsEventArgs arg = new BottomGamepadCutsEventArgs
		{
			moduleOrPageName = "moduleBattlePassTask",
			changeGroupName = changeGroupName
		};
		ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, arg);
	}
}
