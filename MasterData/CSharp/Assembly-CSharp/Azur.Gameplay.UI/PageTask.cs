using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.VersionCheck;
using Cysharp.Text;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pageTask")]
public class PageTask : Page, ICheckable
{
	private const string TASK_GRID = "taskGrid";

	private const string MODULE_MAIN_TASK_INFO = "moduleMainTaskInfo";

	private const string TAB_LIST = "tabList";

	private const string CURRENT_TAB_ID = "currentTabId";

	private const string MODULE_OTHER_TASK_INFO = "moduleOtherTaskInfo";

	private const string ACTIVE_CANCEL_TRACE = "activeCancelTrace";

	private const string ACTIVE_FINISH = "activeFinish";

	private const string ACTIVE_TRACEING = "activeTraceing";

	private const string ACTIVE_TO_TRACE = "activeToTrace";

	private const string ACTIVE_MAP = "activeMap";

	private const string EMPTY_PANEL = "empty_panel";

	private const string TXT_EMPTY_TIP = "txtEmptyTip";

	private const string TXT_EMPTY_TIP_SMALL = "txtEmptyTipSmall";

	private const string ACTIVE_BTNS = "activeBtns";

	private const string ACTIVE_MAIN_MAP = "activeMainMap";

	private const string TXT_MAIN_MAP_BTN = "txtMainMapBtn";

	private const string ACTIVE_EMPTY_TIP_SMALL = "activeEmptyTipSmall";

	private const string ACTIVE_CLICK_MAIN_BTN = "activeClickMainBtn";

	private const string ON_SELECT_TAB = "onSelectTab";

	private const string ON_CLICK_TO_TRACE = "onClickToTrace";

	private const string ON_CLICK_CANCEL_TRACE = "onClickCancelTrace";

	private const string ON_CLICK_MAP = "onClickMap";

	private const string ON_CLICK_MAIN_MAP = "onClickMainMap";

	protected const string MODULE_COMMON_BOTTOM_TAB = "moduleCommonBottomTab";

	private const string MAIN_TASK_AREA = "mainTaskArea";

	private const string OTHER_TASK_AREA = "otherTaskArea";

	private LTableViewBinderWrapTable m_taskGrid;

	private UIBindingBinderWrap<ModuleMainTaskInfo> m_moduleMainTaskInfo;

	private LListBinderModuleWrap<CellTaskTab> m_tabList;

	private LTabGroupBinderWrapInt m_currentTabId;

	private UIBindingBinderWrap<ModuleOtherTaskInfo> m_moduleOtherTaskInfo;

	private GameObjectBinderWrapBool m_activeCancelTrace;

	private GameObjectBinderWrapBool m_activeFinish;

	private GameObjectBinderWrapBool m_activeTraceing;

	private GameObjectBinderWrapBool m_activeToTrace;

	private GameObjectBinderWrapBool m_activeMap;

	private GameObjectBinderWrapBool m_emptyPanel;

	private LTextMeshProUGUIBinderWrap<string> m_txtEmptyTip;

	private LTextMeshProUGUIBinderWrap<string> m_txtEmptyTipSmall;

	private GameObjectBinderWrapBool m_activeBtns;

	private GameObjectBinderWrapBool m_activeMainMap;

	private LTextMeshProUGUIBinderWrap<string> m_txtMainMapBtn;

	private GameObjectBinderWrapBool m_activeEmptyTipSmall;

	private LButtonBinderWrapBool m_activeClickMainBtn;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectTab;

	private LButtonBinderWrap<UnityAction> m_onClickToTrace;

	private LButtonBinderWrap<UnityAction> m_onClickCancelTrace;

	private LButtonBinderWrap<UnityAction> m_onClickMap;

	private LButtonBinderWrap<UnityAction> m_onClickMainMap;

	protected UIBindingBinderWrap<ModuleCommonBottomTab> m_moduleCommonBottomTab;

	private UnityAction<GameObject, int, bool, CellGroupTask> m_taskGrid_CellGroupTask_action;

	private UINavigationBinding m_navigationBinding;

	private TableComponent<CellGroupTask> m_taskGridCellGroupTaskTable;

	private const string ANIM_EMPTY = "animEmpty";

	private const string ANIM_CONTENT = "animContent";

	private Animation m_animEmpty;

	private Animation m_animContent;

	private Dictionary<int, ModuleTaskInfoBase> _TypeId2Module;

	private Dictionary<int, bool> _BlackType;

	private Dictionary<int, Dictionary<int, bool>> newTasks = new Dictionary<int, Dictionary<int, bool>>();

	private List<CellTaskTabData> cellTaskTabDatas = new List<CellTaskTabData>();

	private List<int> starAudioDelayIdList = new List<int>();

	private int firstTabId;

	private List<int> allTabIds = new List<int>();

	private int m_lastSwitchFrame = -1;

	private RefreshCellsFinish m_onListTabsRefreshFinished;

	private Action m_onInitFinishedHandler;

	private bool m_taskAreaConfigsSetupDone;

	private int taskId;

	private bool isEmpty;

	private int typeId;

	private ModuleTaskInfoBase noDoneModule;

	public static bool TryOpenTimeLoop(int taskId, int nodeId)
	{
		if (!AzurWorld.TaskMgr.TryGetExecutingTimeTriggerInfo(taskId, nodeId, out var info))
		{
			return false;
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("selectTime", GetTimeLoopSelectHour(info));
		UIManager.Open("pageTimeLoop", new LuaUIOptions
		{
			table = luaTable
		});
		return true;
	}

	public static bool IsTimeLoopTaskNode(int taskId, int nodeId)
	{
		TaskManager.TaskTimeTriggerInfo info;
		return AzurWorld.TaskMgr.TryGetExecutingTimeTriggerInfo(taskId, nodeId, out info);
	}

	private static int GetTimeLoopSelectHour(TaskManager.TaskTimeTriggerInfo triggerInfo)
	{
		int num = (triggerInfo.IsJumpDay ? Mathf.Max(0, triggerInfo.JumpDay) : 0);
		int num2 = num * 24 + triggerInfo.StartTime;
		if (num == 0 && GameTime.GetNowHour() >= triggerInfo.EndTime)
		{
			num2 += 24;
		}
		return num2;
	}

	private static string FormatTimeOfDay(float timeOfDay)
	{
		if (timeOfDay < 0f)
		{
			return "Unknown";
		}
		return TimeSpan.FromHours(timeOfDay / 100f).ToString("hh\\:mm\\:ss");
	}

	private void AddtaskGridAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "taskGroupItem")
		{
			CellGroupTask arg = m_taskGridCellGroupTaskTable.Spawn(go);
			m_taskGrid_CellGroupTask_action?.Invoke(go, index, isAn, arg);
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_animEmpty = bind.GetComponent<Animation>("animEmpty");
		m_animContent = bind.GetComponent<Animation>("animContent");
		m_taskGrid = new LTableViewBinderWrapTable("taskGrid", bind);
		m_moduleMainTaskInfo = new UIBindingBinderWrap<ModuleMainTaskInfo>("moduleMainTaskInfo", bind, this);
		m_tabList = new LListBinderModuleWrap<CellTaskTab>("tabList", bind, this);
		m_currentTabId = new LTabGroupBinderWrapInt("currentTabId", bind);
		m_moduleOtherTaskInfo = new UIBindingBinderWrap<ModuleOtherTaskInfo>("moduleOtherTaskInfo", bind, this);
		m_activeCancelTrace = new GameObjectBinderWrapBool("activeCancelTrace", bind);
		m_activeFinish = new GameObjectBinderWrapBool("activeFinish", bind);
		m_activeTraceing = new GameObjectBinderWrapBool("activeTraceing", bind);
		m_activeToTrace = new GameObjectBinderWrapBool("activeToTrace", bind);
		m_activeMap = new GameObjectBinderWrapBool("activeMap", bind);
		m_emptyPanel = new GameObjectBinderWrapBool("empty_panel", bind);
		m_txtEmptyTip = new LTextMeshProUGUIBinderWrap<string>("txtEmptyTip", bind);
		m_txtEmptyTipSmall = new LTextMeshProUGUIBinderWrap<string>("txtEmptyTipSmall", bind);
		m_activeBtns = new GameObjectBinderWrapBool("activeBtns", bind);
		m_activeMainMap = new GameObjectBinderWrapBool("activeMainMap", bind);
		m_txtMainMapBtn = new LTextMeshProUGUIBinderWrap<string>("txtMainMapBtn", bind);
		m_activeEmptyTipSmall = new GameObjectBinderWrapBool("activeEmptyTipSmall", bind);
		m_activeClickMainBtn = new LButtonBinderWrapBool("activeClickMainBtn", bind);
		m_onSelectTab = new LTabGroupBinderWrap<UnityAction<int>>("onSelectTab", bind);
		m_onClickToTrace = new LButtonBinderWrap<UnityAction>("onClickToTrace", bind);
		m_onClickCancelTrace = new LButtonBinderWrap<UnityAction>("onClickCancelTrace", bind);
		m_onClickMap = new LButtonBinderWrap<UnityAction>("onClickMap", bind);
		m_onClickMainMap = new LButtonBinderWrap<UnityAction>("onClickMainMap", bind);
		m_taskGridCellGroupTaskTable = AddComponent<TableComponent<CellGroupTask>>();
		m_taskGrid.SetOnAddAction(AddtaskGridAction);
		m_moduleCommonBottomTab = new UIBindingBinderWrap<ModuleCommonBottomTab>("moduleCommonBottomTab", bind, this);
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleMainTaskInfo.Dispose();
		m_tabList.Dispose();
		m_moduleOtherTaskInfo.Dispose();
		m_taskGrid.Dispose();
		m_moduleCommonBottomTab.Dispose();
	}

	public override void Created()
	{
		_TypeId2Module = new Dictionary<int, ModuleTaskInfoBase>
		{
			{ 1, m_moduleMainTaskInfo.Value },
			{ 2, m_moduleOtherTaskInfo.Value },
			{ 3, m_moduleMainTaskInfo.Value },
			{ 4, m_moduleOtherTaskInfo.Value },
			{ 5, m_moduleOtherTaskInfo.Value },
			{ 7, m_moduleOtherTaskInfo.Value },
			{ 10, m_moduleOtherTaskInfo.Value }
		};
		_BlackType = new Dictionary<int, bool>
		{
			{ 1, true },
			{ 2, true },
			{ 3, false },
			{ 4, true },
			{ 5, true },
			{ 7, true },
			{ 10, true }
		};
		newTasks.Clear();
		m_onSelectTab.Add = SwitchTaskPage;
		m_onClickToTrace.Add = TraceTask;
		m_onClickCancelTrace.Add = CancelTraceTask;
		m_onClickMap.Add = OpenBigMap;
		m_onClickMainMap.Add = OpenMainBigMap;
		m_tabList.SetOnAddAction(OnTaskTabCell);
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.DungeonMgr.CheckIsDungeonScene())
		{
			return false;
		}
		if (LuaShitManager.BattleDataManager.DoFunc<bool>("checkPlayerBattle"))
		{
			string data = LuaShitManager.BattleDataManager.DoFunc<int, string>("getBattleBlockTips", 1022);
			AzurWorld.FlymsgManager.ShowNormalMsg(data);
			return false;
		}
		AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(14);
		return true;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		LogTaskOpenParams();
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnEventRefreshTask);
		m_moduleMainTaskInfo.Value.HideTask();
		m_moduleOtherTaskInfo.Value.HideTask();
		InitTabs();
		RefreshNewTask();
		if (options is LuaUIOptions luaUIOptions)
		{
			LuaTable luaTable = luaUIOptions.table.Get<string, LuaTable>("jumpParams");
			if (luaUIOptions.table.ContainsKey("taskId"))
			{
				luaUIOptions.table.Get<string, int>("taskId");
			}
			if (luaTable != null && luaTable.Length > 0)
			{
				int num = luaTable.Get<int, int>(1);
				int num2 = -1;
				int num3 = -1;
				switch (num)
				{
				case 1:
					num2 = luaTable.Get<int, int>(2);
					break;
				case 2:
					num3 = luaTable.Get<int, int>(2);
					break;
				}
				if (num3 > 0)
				{
					JumpTask(num3);
				}
				else if (num2 > 0)
				{
					m_currentTabId.Value = num2;
					m_moduleCommonBottomTab.Value.SelectTabById(num2, notify: false);
					SwitchTaskPage(num2);
				}
				else
				{
					m_currentTabId.Value = firstTabId;
					m_moduleCommonBottomTab.Value.SelectTabById(firstTabId, notify: false);
				}
			}
			else
			{
				JumpParamOption(luaUIOptions);
			}
		}
		else
		{
			JumpParamOption(null);
		}
		LTableView value = m_taskGrid.Value;
		value.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(value.refreshCellsFinish, new RefreshCellsFinish(OnTaskGridRefreshFinished));
		m_onListTabsRefreshFinished = () =>
		{
			TrySetupTaskAreaConfigs();
			LTableView value3 = m_moduleCommonBottomTab.Value.listTabs.Value;
			value3.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(value3.refreshCellsFinish, m_onListTabsRefreshFinished);
			m_onListTabsRefreshFinished = null;
			if (m_taskAreaConfigsSetupDone && m_onInitFinishedHandler != null)
			{
				inputActionBinding.OnInitFinished -= m_onInitFinishedHandler;
				m_onInitFinishedHandler = null;
			}
		};
		LTableView value2 = m_moduleCommonBottomTab.Value.listTabs.Value;
		value2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Combine(value2.refreshCellsFinish, m_onListTabsRefreshFinished);
		m_onInitFinishedHandler = () =>
		{
			TrySetupTaskAreaConfigs();
			inputActionBinding.OnInitFinished -= m_onInitFinishedHandler;
			m_onInitFinishedHandler = null;
			if (m_taskAreaConfigsSetupDone && m_onListTabsRefreshFinished != null)
			{
				LTableView value3 = m_moduleCommonBottomTab.Value.listTabs.Value;
				value3.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(value3.refreshCellsFinish, m_onListTabsRefreshFinished);
				m_onListTabsRefreshFinished = null;
			}
		};
		inputActionBinding.OnInitFinished += m_onInitFinishedHandler;
		UIPageAreaStateMachine.instance.AddKeyListener(name, "mainTaskArea", EInputKeyType.EGamepadUI_L1, OnPrevTab);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "mainTaskArea", EInputKeyType.EGamepadUI_R1, OnNextTab);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "otherTaskArea", EInputKeyType.EGamepadUI_L1, OnPrevTab);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "otherTaskArea", EInputKeyType.EGamepadUI_R1, OnNextTab);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnEventRefreshTask);
		m_onSelectTab.Remove = SwitchTaskPage;
		m_onClickToTrace.Remove = TraceTask;
		m_onClickCancelTrace.Remove = CancelTraceTask;
		m_onClickMap.Remove = OpenBigMap;
		m_onClickMainMap.Remove = OpenMainBigMap;
		ClearAnimTimer();
		LTableView value = m_taskGrid.Value;
		value.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(value.refreshCellsFinish, new RefreshCellsFinish(OnTaskGridRefreshFinished));
		if (m_onListTabsRefreshFinished != null)
		{
			LTableView value2 = m_moduleCommonBottomTab.Value.listTabs.Value;
			value2.refreshCellsFinish = (RefreshCellsFinish)Delegate.Remove(value2.refreshCellsFinish, m_onListTabsRefreshFinished);
			m_onListTabsRefreshFinished = null;
		}
		if (m_onInitFinishedHandler != null)
		{
			inputActionBinding.OnInitFinished -= m_onInitFinishedHandler;
			m_onInitFinishedHandler = null;
		}
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "mainTaskArea", EInputKeyType.EGamepadUI_L1, OnPrevTab);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "mainTaskArea", EInputKeyType.EGamepadUI_R1, OnNextTab);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "otherTaskArea", EInputKeyType.EGamepadUI_L1, OnPrevTab);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "otherTaskArea", EInputKeyType.EGamepadUI_R1, OnNextTab);
	}

	private void OnEventRefreshTask(ETaskEvent id, VarList args)
	{
		RefreshNewTask();
		ModuleTaskInfoBase curTaskModule = GetCurTaskModule();
		if (curTaskModule != null)
		{
			curTaskModule.ShowTask(typeId);
			SetEmptyPanelShow(!curTaskModule.isShow);
		}
	}

	private void LogTaskOpenParams()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4;
		int num5;
		string text;
		if (options is LuaUIOptions luaUIOptions)
		{
			num4 = (luaUIOptions.table.ContainsKey("taskId") ? luaUIOptions.table.Get<string, int>("taskId") : 0);
			num5 = 0;
			LuaTable luaTable = luaUIOptions.table.Get<string, LuaTable>("jumpParams");
			if (luaTable != null && luaTable.Length > 0)
			{
				num = luaTable.Get<int, int>(1);
				if (luaTable.Length > 1)
				{
					switch (num)
					{
					case 1:
						num3 = luaTable.Get<int, int>(2);
						break;
					case 2:
						num2 = luaTable.Get<int, int>(2);
						break;
					}
				}
				List<string> list = new List<string>();
				for (int i = 1; i <= luaTable.Length; i++)
				{
					list.Add(luaTable.Get<int, int>(i).ToString());
				}
				text = string.Join(",", list);
			}
			else
			{
				text = "未传入";
			}
		}
		else if (options is PageTaskOptions pageTaskOptions)
		{
			num4 = pageTaskOptions.taskId;
			num5 = pageTaskOptions.tabId;
			if (pageTaskOptions.jumpParams.Count > 0)
			{
				num = pageTaskOptions.jumpParams.get_Item(0);
				if (pageTaskOptions.jumpParams.Count > 1)
				{
					switch (num)
					{
					case 1:
						num3 = pageTaskOptions.jumpParams.get_Item(1);
						break;
					case 2:
						num2 = pageTaskOptions.jumpParams.get_Item(1);
						break;
					}
				}
			}
			text = ((pageTaskOptions.jumpParams.Count > 0) ? string.Join(",", pageTaskOptions.jumpParams) : "未传入");
		}
		else
		{
			num4 = 0;
			num5 = 0;
			text = "未传入";
		}
		string text2 = num switch
		{
			2 => "任务跳转", 
			1 => "页签跳转", 
			_ => "未知", 
		};
		_ = $"[副本任务] 外部打开任务页参数：任务ID={num4}，任务页签={GetTaskTabInfoByTaskId(num4)}，页签ID={num5}，页签={GetTaskTabInfo(num5)}，跳转类型={text2}，跳转参数=[{text}]，跳转任务ID={num2}，跳转任务页签={GetTaskTabInfoByTaskId(num2)}，跳转页签ID={num3}，跳转页签={GetTaskTabInfo(num3)}";
	}

	private static string GetTaskTabInfoByTaskId(int taskId)
	{
		if (taskId <= 0 || !TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			if (taskId > 0)
			{
				return "任务配置不存在";
			}
			return "未传入";
		}
		return GetTaskTabInfo(TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).tabType);
	}

	private static string GetTaskTabInfo(int tabId)
	{
		if (tabId <= 0)
		{
			return "未传入";
		}
		if (!TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().HasKey(tabId))
		{
			return "页签配置不存在";
		}
		return $"{tabId}({TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(tabId).name.value})";
	}

	private void OnTaskTabCell(GameObject go, int index, bool isAnim, CellTaskTab cell)
	{
		if (cellTaskTabDatas != null && cellTaskTabDatas.Count != 0)
		{
			CellTaskTabData cellTaskTabData = cellTaskTabDatas.get_Item(index);
			cell.InitData(cellTaskTabData);
		}
	}

	private void InitTabs()
	{
		CommonBottomTabParam commonBottomTabParam = ClassManager.Get<CommonBottomTabParam>();
		TDTaskTypeTable instance = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance();
		cellTaskTabDatas.Clear();
		foreach (KeyValuePair<int, TDTaskType> item in instance)
		{
			if (item.Value.show != 0)
			{
				bool activeTrace = CheckTypeIsTracing(item.Value.id);
				if (_BlackType.get_Item(item.Value.id))
				{
					string reddot = ((item.Value.id != 1) ? ZString.Format("TaskTab_{0}", item.Value.id) : "");
					commonBottomTabParam.tabs.Add(new CommonBottomTabItemData
					{
						icon = item.Value.taskIcon[0],
						title = item.Value.name.value,
						tabId = item.Value.id,
						reddot = reddot,
						userData = item.Value.order,
						activeTrace = activeTrace,
						pos_redotOff = new Vector2(-114.91f, -16.68f),
						pos_redotOn = new Vector2(-17.9f, -16.68f)
					});
				}
			}
		}
		commonBottomTabParam.tabs.Sort((CommonBottomTabItemData dataA, CommonBottomTabItemData dataB) => ((int)dataA.userData >= (int)dataB.userData) ? 1 : (-1));
		if (commonBottomTabParam.tabs.Count > 0)
		{
			firstTabId = commonBottomTabParam.tabs.get_Item(0).tabId;
		}
		allTabIds.Clear();
		commonBottomTabParam.tabs.ForEach((CommonBottomTabItemData data) =>
		{
			allTabIds.Add(data.tabId);
		});
		commonBottomTabParam.style = CommonBottomTabParam.Style.Dark;
		commonBottomTabParam.defaultSelectIndex = 0;
		if (typeId > 0)
		{
			int num = commonBottomTabParam.tabs.FindIndex((CommonBottomTabItemData data) => data.tabId == typeId);
			if (num >= 0)
			{
				commonBottomTabParam.defaultSelectIndex = num;
			}
		}
		commonBottomTabParam.onTabSelected = OnClickTab;
		m_moduleCommonBottomTab.Value.SetData(commonBottomTabParam);
	}

	protected void OnClickTab(int index, CommonBottomTabItemData data)
	{
		int tabId = data.tabId;
		SwitchTaskPage(tabId);
		_ = AzurWorld.playerMgr.myPlayerId;
		_ = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
	}

	private void JumpParamOption(LuaUIOptions luaOption)
	{
		List<int> traceTaskList = AzurWorld.TaskMgr.GetTraceTaskList();
		int num = -1;
		int num2 = 0;
		if (luaOption != null)
		{
			num = luaOption.table.Get<string, int>("taskId");
		}
		if (num < 0 && traceTaskList.Count > 0)
		{
			for (int i = 0; i < traceTaskList.Count; i++)
			{
				int num3 = traceTaskList.get_Item(i);
				if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(num3))
				{
					TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num3);
					if (num < 0 && data.type == 1)
					{
						num = num3;
					}
				}
				else
				{
					MJLog.LogError("任务Id {0} 不存在 请检查task.csv表", num3, ELogModule.Task);
				}
			}
		}
		if (num > 0)
		{
			JumpTask(num);
		}
		else if (num2 > 0)
		{
			m_currentTabId.Value = num2;
		}
		else
		{
			m_currentTabId.Value = firstTabId;
		}
	}

	private bool CheckTypeIsTracing(int type)
	{
		if (type == 1)
		{
			return true;
		}
		List<int> nowTransTaskIdList = AzurWorld.TaskMgr.GetNowTransTaskIdList();
		int count = nowTransTaskIdList.Count;
		for (int i = 0; i < count; i++)
		{
			if (type == TDBaseTable<TDTaskTable, TDTask, int>.GetData(nowTransTaskIdList.get_Item(i)).tabType)
			{
				return true;
			}
		}
		return false;
	}

	private void RefreshTabTrace()
	{
		foreach (int allTabId in allTabIds)
		{
			CellCommonBottomTab tabCell = m_moduleCommonBottomTab.Value.GetTabCell(allTabId);
			bool activeTraceOff = (tabCell.activeTraceOn = CheckTypeIsTracing(allTabId));
			tabCell.activeTraceOff = activeTraceOff;
		}
	}

	private void SwitchTaskPage(int _typeId)
	{
		bool flag = typeId > 0;
		ModuleTaskInfoBase curTaskModule = GetCurTaskModule();
		ModuleTaskInfoBase taskModule = GetTaskModule(_typeId);
		typeId = _typeId;
		if (taskModule == null)
		{
			curTaskModule?.HideTask();
			SetEmptyPanelShow(isShow: true);
			return;
		}
		if (noDoneModule != null)
		{
			noDoneModule.HideTask();
			noDoneModule = null;
		}
		taskModule.ShowTask(typeId, flag && !isEmpty);
		if (taskModule.isShow && curTaskModule != null && curTaskModule != taskModule)
		{
			curTaskModule.HideTask();
		}
		SetEmptyPanelShow(!taskModule.isShow, curTaskModule, flag);
		string areaName = ((_typeId == 1 || _typeId == 3) ? "mainTaskArea" : "otherTaskArea");
		UIPageAreaStateMachine.instance.RequireSwitchArea(name, areaName, isReplace: true, -1, -1, isPop: false, ignoreSwitchCheck: true);
	}

	private ModuleTaskInfoBase GetCurTaskModule()
	{
		if (isEmpty)
		{
			return null;
		}
		return GetTaskModule(typeId);
	}

	private ModuleTaskInfoBase GetTaskModule(int _typeId)
	{
		if (_typeId <= 0)
		{
			return null;
		}
		if (_TypeId2Module.TryGetValue(_typeId, out var value))
		{
			return value;
		}
		MJLog.LogError("该类型未开发:{0}", _typeId, ELogModule.Task);
		return null;
	}

	private void JumpTask(int taskId)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		ETaskTabType tabType = (ETaskTabType)data.tabType;
		GetTaskModule(data.tabType)?.SetDefaultOpenTaskId(taskId);
		if (tabType != (ETaskTabType)m_currentTabId.Value)
		{
			if (tabType != ETaskTabType.MAIN && tabType != ETaskTabType.BRANCH && tabType != ETaskTabType.ROLE && tabType != ETaskTabType.ACTIVITY)
			{
				m_currentTabId.Value = 1;
				m_moduleCommonBottomTab.Value.SelectTabById(1, notify: false);
			}
			else
			{
				m_currentTabId.Value = (int)tabType;
				m_moduleCommonBottomTab.Value.SelectTabById((int)tabType, notify: false);
			}
		}
		SwitchTaskPage(m_currentTabId.Value);
	}

	private void SetEmptyPanelShow(bool isShow, ModuleTaskInfoBase lastModule = null, bool isPlayAnim = false)
	{
		if (isShow)
		{
			string value = ((typeId != 1) ? TDWordsTable.GetValue("ui_task_none") : TDWordsTable.GetValue("notice_task_main_notask"));
			m_txtEmptyTip.Value = value;
		}
		if (isEmpty == isShow)
		{
			return;
		}
		isEmpty = isShow;
		bool value2 = typeId != 1;
		m_activeEmptyTipSmall.Value = value2;
		m_activeBtns.Value = !isShow;
		if (!isPlayAnim)
		{
			m_emptyPanel.Value = isShow;
			if (isEmpty && lastModule != null)
			{
				lastModule.HideTask();
			}
			return;
		}
		m_animEmpty.Stop();
		m_animContent.Stop();
		if (isShow)
		{
			m_animEmpty.Play("anim_task_empty_show");
			m_animContent.Play("anim_task_content_hide");
			m_emptyPanel.Value = true;
			noDoneModule = lastModule;
			AddChangeTypeAnimTimer(0.333f, (float d) =>
			{
				if (lastModule != null)
				{
					lastModule.HideTask();
					noDoneModule = null;
				}
			});
		}
		else
		{
			m_animEmpty.Play("anim_task_empty_hide");
			m_animContent.Play("anim_task_content_show");
			AddChangeTypeAnimTimer(0.233f, (float d) =>
			{
				m_emptyPanel.Value = false;
				AudioManager.Play("Play_SFX_System_UI_Mission_Open");
			});
		}
	}

	private void AddChangeTypeAnimTimer(float time, Action<float> callBack)
	{
		ClearAnimTimer();
		int item = TimerMgr.instance.Once((float d) =>
		{
			callBack(d);
		}, time);
		starAudioDelayIdList.Add(item);
	}

	private void ClearAnimTimer()
	{
		foreach (int starAudioDelayId in starAudioDelayIdList)
		{
			TimerMgr.instance.Stop(starAudioDelayId);
		}
		starAudioDelayIdList.Clear();
	}

	public void OnShowTask(int taskId)
	{
		HandleCurrentTaskBtn(taskId);
		RemoveNewTask(taskId);
	}

	private void HandleCurrentTaskBtn(int _taskId)
	{
		taskId = _taskId;
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		bool flag = data.type == 3;
		bool flag2 = data.type == 1;
		bool flag3 = IsInLineReviewState();
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(taskId);
		bool flag4 = IsTimeLoopTaskNode(taskId, excuteNode);
		if (AzurWorld.TaskMgr.GetTaskUIModule().IsTaskInLimitStep(taskId))
		{
			m_activeToTrace.Value = false;
			m_activeTraceing.Value = false;
			m_activeCancelTrace.Value = false;
			m_activeMap.Value = !flag2 & flag4;
			if (flag2)
			{
				m_activeMainMap.Value = !flag3;
				TaskInfoData taskInfoData = default;
				if (excuteNode >= 0)
				{
					List<TaskInfoData> nodeInfoParam = AzurWorld.TaskMgr.GetNodeInfoParam(taskId, excuteNode);
					if (nodeInfoParam != null && nodeInfoParam.Count > 0)
					{
						_ = nodeInfoParam.Count;
						taskInfoData = nodeInfoParam.get_Item(0);
					}
				}
				string text = null;
				if (taskInfoData.conditionInfoId != 0L)
				{
					if (TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().HasKey(taskInfoData.conditionInfoId))
					{
						text = TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetData(taskInfoData.conditionInfoId).shortLockText.value;
						m_txtMainMapBtn.Value = text;
					}
					else
					{
						MJLog.LogError("conditionInfoId:{0} 不在task_target表里 请检查一下任务编辑器和表", taskInfoData.conditionInfoId, ELogModule.Task);
					}
				}
			}
			else
			{
				m_activeMainMap.Value = false;
			}
			return;
		}
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			MJLog.LogError("任务id{0}为空 请检查task.csv表数据", taskId, ELogModule.Task);
			return;
		}
		if (flag)
		{
			m_activeToTrace.Value = false;
			m_activeTraceing.Value = true;
			m_activeCancelTrace.Value = false;
			m_activeMainMap.Value = false;
			List<TaskMapTriggerData> taskNodeCommonData = AzurWorld.TaskMgr.GetTaskNodeCommonData(taskId);
			bool flag5 = false;
			for (int i = 0; i < taskNodeCommonData.Count; i++)
			{
				TaskMapTriggerData taskMapTriggerData = taskNodeCommonData.get_Item(i);
				if (taskMapTriggerData.sceneId > 0 && taskMapTriggerData.birthId > 0)
				{
					flag5 = true;
					break;
				}
			}
			m_activeMap.Value = flag5 && AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(31);
		}
		else if (AzurWorld.TaskMgr.GetIsTraceTask(taskId))
		{
			m_activeToTrace.Value = false;
			m_activeTraceing.Value = false;
			m_activeCancelTrace.Value = !flag2;
			m_activeMainMap.Value = flag2 && !flag3;
			m_activeMap.Value = !flag2 && AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(31);
		}
		else
		{
			m_activeToTrace.Value = true;
			m_activeTraceing.Value = false;
			m_activeCancelTrace.Value = false;
			m_activeMainMap.Value = false;
			m_activeMap.Value = false;
		}
		if (flag2)
		{
			m_activeToTrace.Value = false;
			m_activeMainMap.Value = !flag3;
			if (taskId > 0 && taskId == AzurWorld.TaskMgr.GetTaskUIModule().GetNextTaskId())
			{
				List<int> param = AzurWorld.TaskMgr.GetTaskIsOpenCondition(taskId).param;
				for (int j = 0; j < param.Count - 1; j += 2)
				{
					if (param.get_Item(j) <= 0)
					{
						continue;
					}
					if (TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetInstance().HasKey(param.get_Item(j)))
					{
						TDCommonCondition data2 = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(param.get_Item(j));
						string text2 = data2.name;
						string value = data2.descShow.value;
						string text3 = "None";
						if (text2 == "Level")
						{
							text3 = value.Replace("{playerlevel}", param.get_Item(j + 1).ToString());
							m_txtMainMapBtn.Value = text3;
						}
					}
					else
					{
						MJLog.LogError("条件数据不存在 condition {0} 请检查common_condition.csv表", param.get_Item(j), ELogModule.Task);
					}
				}
			}
		}
		if (!flag2 & flag4)
		{
			m_activeMap.Value = true;
		}
	}

	private bool IsInLineReviewState()
	{
		return VersionCheckHelper.IsInLineReviewState();
	}

	private void RefreshTraceTask()
	{
		RefreshTabTrace();
		GetCurTaskModule()?.RefreshTrace();
		HandleCurrentTaskBtn(taskId);
	}

	private void SetTracedTask(bool isTrace)
	{
		if (AzurWorld.FunctionModuleForbidMgr.CheckIsFunctionModuleForbid(EForbidModuleType.ChangeTaskTrack, isRefuseReq: true))
		{
			return;
		}
		bool isTaskKiboTransfer = AzurWorld.TaskMgr.CheckTaskKiboTransfer(taskId);
		if (AzurWorld.TaskMgr.GetIsTraceTask(taskId))
		{
			if (!isTrace)
			{
				if (isTaskKiboTransfer)
				{
					ShowTaskTip("notice_special_cannot_cancel_task");
				}
				StoreManager.GetStore<TaskStore>().DisposeTraceTask(taskId, () =>
				{
					RefreshTraceTask();
				});
			}
		}
		else
		{
			if (!isTrace)
			{
				return;
			}
			StoreManager.GetStore<TaskStore>().SetTraceTask(taskId, (int _, object _) =>
			{
				RefreshTraceTask();
				if (AzurWorld.TaskMgr.CheckTaskNodeMutexOccupiedByOther(taskId))
				{
					UIManager.Close(name);
				}
				else
				{
					OpenBigMap((bool isTrue) =>
					{
						UIManager.Close(name);
						string key = ((!isTaskKiboTransfer) ? "task_changetasktrace_content" : "notice_special_cannot_set_trace_task");
						AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue(key));
					});
				}
			}, suppressRealTaskTraceStart: true);
			RefreshMainTaskHud(isTrace);
		}
	}

	private void ShowTaskTip(string txtContentKey, Action cb = null)
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("task_changetasktrace_title");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue(txtContentKey);
		pageCommonTipParams.closeCallback = cb;
		pageCommonTipParams.hideConfirm = true;
		pageCommonTipParams.hideCancel = true;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void RefreshNewTask()
	{
		List<int> taskExecuteTaskId = AzurWorld.TaskMgr.GetTaskExecuteTaskId();
		newTasks.Clear();
		for (int i = 0; i < taskExecuteTaskId.Count; i++)
		{
			if (GameUtil.GetLocalIntVal($"NewTask_{taskExecuteTaskId.get_Item(i)}") == 1)
			{
				continue;
			}
			if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskExecuteTaskId.get_Item(i)))
			{
				TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskExecuteTaskId.get_Item(i));
				if (!newTasks.ContainsKey(data.tabType))
				{
					newTasks.Add(data.tabType, new Dictionary<int, bool>());
				}
				newTasks.get_Item(data.tabType).set_Item(taskExecuteTaskId.get_Item(i), true);
			}
			else
			{
				MJLog.LogError("任务Id {0} 不存在 请检查task.csv", taskExecuteTaskId.get_Item(i), ELogModule.Task);
			}
		}
		foreach (int allTabId in allTabIds)
		{
			if (newTasks.ContainsKey(allTabId))
			{
				CellCommonBottomTab tabCell = m_moduleCommonBottomTab.Value.GetTabCell(allTabId);
				if (tabCell != null)
				{
					tabCell.activeRed = true;
				}
			}
		}
	}

	private void RemoveNewTask(int taskId)
	{
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (!newTasks.ContainsKey(data.tabType) || !newTasks.get_Item(data.tabType).ContainsKey(taskId) || !newTasks.get_Item(data.tabType).get_Item(taskId))
		{
			return;
		}
		newTasks.get_Item(data.tabType).Remove(taskId);
		GameUtil.SetLocalValue($"NewTask_{taskId}", 1);
		if (newTasks.get_Item(data.tabType).Count != 0)
		{
			return;
		}
		foreach (int allTabId in allTabIds)
		{
			if (data.tabType == allTabId)
			{
				CellCommonBottomTab tabCell = m_moduleCommonBottomTab.Value.GetTabCell(allTabId);
				if (tabCell != null)
				{
					tabCell.activeRed = false;
				}
			}
		}
	}

	private void OpenBigMap(Action<bool> cb = null)
	{
		OpenTaskJumpTarget(taskId, cb);
	}

	private void OpenBigMap()
	{
		OpenTaskJumpTarget(taskId);
	}

	private void OpenMainBigMap()
	{
		OpenTaskJumpTarget(taskId);
	}

	public static void OpenTaskJumpTarget(int taskId, Action<bool> openMapCallback = null, bool isScreenShortcutTrigger = false)
	{
		if (taskId <= 0)
		{
			return;
		}
		if (isScreenShortcutTrigger)
		{
			RefreshTaskScreenUIEffect(taskId);
		}
		if (!AzurWorld.TaskMgr.GetTaskUIModule().IsTaskInLimitStep(taskId) && !TryJumpLevelUnlock(taskId))
		{
			int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(taskId);
			if (IsTimeLoopTaskNode(taskId, excuteNode) && TryOpenTimeLoop(taskId, excuteNode))
			{
				openMapCallback?.Invoke(obj: true);
			}
			else if (!TryJumpCommonJump(taskId) && (!isScreenShortcutTrigger || !IsTaskTargetInCurrentScene(taskId)))
			{
				AzurWorld.TaskMgr.OpenMapByTaskId(taskId, -1, -1, openMapCallback, forceShowTask: true);
			}
		}
	}

	private static bool IsTaskTargetInCurrentScene(int taskId)
	{
		List<TraceInfoBase> taskTraceInfos = AzurWorld.TaskMgr.GetTaskTraceInfos(taskId);
		if (taskTraceInfos == null || AzurWorld.Instance == null)
		{
			return false;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		foreach (TraceInfoBase item in taskTraceInfos)
		{
			TaskMapTriggerData taskMapTriggerData = item?.TriggerData;
			if (taskMapTriggerData != null && taskMapTriggerData.sceneId > 0 && taskMapTriggerData.birthId > 0)
			{
				return taskMapTriggerData.sceneId == curWorldId;
			}
		}
		return false;
	}

	private static void RefreshTaskScreenUIEffect(int taskId)
	{
		VarList args = VarList.Get() < taskId;
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshScreenUIEffect, args);
	}

	private static bool TryJumpLevelUnlock(int taskId)
	{
		List<int> param = AzurWorld.TaskMgr.GetTaskIsOpenCondition(taskId).param;
		for (int i = 0; i < param.Count - 1; i += 2)
		{
			if (param.get_Item(i) <= 0 || !TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetInstance().HasKey(param.get_Item(i)))
			{
				continue;
			}
			TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(param.get_Item(i));
			List<int> cond = new List<int>
			{
				param.get_Item(i),
				param.get_Item(i + 1)
			};
			if (!(data.name != "Level") && !AzurWorld.ConditionMgr.CheckCond(cond))
			{
				int intVal = TDGameTable.GetData("TASK_LEVEL_UNLOCK_JUMP").intVal;
				if (intVal > 0)
				{
					AzurWorld.JumpMgr.JumpToCs(intVal);
				}
				else
				{
					MJLog.LogError("game表中的TASK_LEVEL_UNLOCK_JUMP的字段配的JumpId{0} 请检查一下", intVal, ELogModule.ModuleTask);
				}
				return true;
			}
		}
		return false;
	}

	private static bool TryJumpCommonJump(int taskId)
	{
		List<TraceInfoBase> taskTraceInfos = AzurWorld.TaskMgr.GetTaskTraceInfos(taskId);
		if (taskTraceInfos == null || taskTraceInfos.Count == 0)
		{
			return false;
		}
		int num = (int)taskTraceInfos.get_Item(0).TriggerData.targetId;
		if (!TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().HasKey(num))
		{
			return false;
		}
		int commonJump = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData(num).commonJump;
		if (commonJump > 0)
		{
			AzurWorld.JumpMgr.JumpToCs(commonJump);
			return true;
		}
		MJLog.LogError("task_condition表中的{0}没有配jumpId 请检查一下", num, ELogModule.ModuleTask);
		return false;
	}

	private void RefreshMainTaskHud(bool isOpen)
	{
		VarList varList = VarList.Get();
		varList.AddInt(1);
		varList.AddBool(isOpen);
		EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList);
	}

	private void TraceTask()
	{
		SetTracedTask(isTrace: true);
	}

	private void CancelTraceTask()
	{
		SetTracedTask(isTrace: false);
	}

	private void TrySetupTaskAreaConfigs()
	{
		if (!(inputActionBinding == null) && !m_taskAreaConfigsSetupDone)
		{
			UIInputActionBinding.BindAreaConfig bindAreaConfig = inputActionBinding.FindAreaByName("mainTaskArea");
			UIInputActionBinding.BindAreaConfig bindAreaConfig2 = inputActionBinding.FindAreaByName("otherTaskArea");
			if (bindAreaConfig != null && bindAreaConfig2 != null)
			{
				m_taskAreaConfigsSetupDone = true;
				bindAreaConfig.ClearIconBindConfigs();
				bindAreaConfig2.ClearIconBindConfigs();
				AddIconBindConfig(bindAreaConfig);
				AddIconBindConfig(bindAreaConfig2);
				bindAreaConfig.InitIconBindConfigs();
			}
		}
	}

	private void AddIconBindConfig(UIInputActionBinding.BindAreaConfig areaConfig)
	{
		if (areaConfig != null)
		{
			UIInputActionBinding.InputIconBindConfig inputIconBindConfig = new UIInputActionBinding.InputIconBindConfig();
			inputIconBindConfig.inputKeyTypeName = "EGamepadUI_L1";
			inputIconBindConfig.anchorType = EAnchorType.Left;
			inputIconBindConfig.bindObject = m_moduleCommonBottomTab.Value.GetCellByIndex(0)?.gameObject;
			inputIconBindConfig.scale = 1f;
			inputIconBindConfig.offset = new Vector3(-20f, 0f, 0f);
			List<UIInputActionBinding.InputIconBindConfig> list = new List<UIInputActionBinding.InputIconBindConfig>();
			if (areaConfig.inputIconBindConfigs != null)
			{
				list.AddRange(areaConfig.inputIconBindConfigs);
			}
			list.Add(inputIconBindConfig);
			int num = m_moduleCommonBottomTab.Value.GetCellCount() - 1;
			if (num > 0)
			{
				UIInputActionBinding.InputIconBindConfig inputIconBindConfig2 = new UIInputActionBinding.InputIconBindConfig();
				inputIconBindConfig2.inputKeyTypeName = "EGamepadUI_R1";
				inputIconBindConfig2.anchorType = EAnchorType.Right;
				inputIconBindConfig2.bindObject = m_moduleCommonBottomTab.Value.GetCellByIndex(num)?.gameObject;
				inputIconBindConfig2.scale = 1f;
				inputIconBindConfig2.offset = new Vector3(10f, 0f, 0f);
				list.Add(inputIconBindConfig2);
			}
			areaConfig.inputIconBindConfigs = list.ToArray();
		}
	}

	private void OnTaskGridRefreshFinished()
	{
		if (UIPageAreaStateMachine.instance.IsCurrentArea(name, "otherTaskArea"))
		{
			m_navigationBinding?.ResetCurrentArea();
		}
	}

	private void OnPrevTab(bool isPress)
	{
		if (Time.frameCount != m_lastSwitchFrame)
		{
			m_lastSwitchFrame = Time.frameCount;
			m_moduleCommonBottomTab.Value.SwitchToPrevTab();
			if ((bool)m_navigationBinding && !UIPageAreaStateMachine.instance.IsCurrentArea(name, "otherTaskArea"))
			{
				m_navigationBinding.ResetCurrentArea();
			}
		}
	}

	private void OnNextTab(bool isPress)
	{
		if (Time.frameCount != m_lastSwitchFrame)
		{
			m_lastSwitchFrame = Time.frameCount;
			m_moduleCommonBottomTab.Value.SwitchToNextTab();
			if ((bool)m_navigationBinding && !UIPageAreaStateMachine.instance.IsCurrentArea(name, "otherTaskArea"))
			{
				m_navigationBinding.ResetCurrentArea();
			}
		}
	}
}
