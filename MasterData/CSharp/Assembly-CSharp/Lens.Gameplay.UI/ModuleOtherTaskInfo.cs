using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleOtherTaskInfo : ModuleTaskInfoBase
{
	private class PageType
	{
		public const int SubTask = 2;

		public const int Activity = 4;
	}

	private const string SELECT_TASK_TAB_ID = "selectTaskTabId";

	private const string TAB_LIST = "tabList";

	private const string TXT_NAME = "txtName";

	private const string TXT_NAME_ON = "txtNameOn";

	private const string TXT_MAP = "txtMap";

	private const string TARGET_LIST = "targetList";

	private const string TXT_DES = "txtDes";

	private const string ACTIVE_SIGN = "activeSign";

	private const string TXT_SIGN = "txtSign";

	private const string SELECTED_REWARD_TAB_ID = "selectedRewardTabId";

	private const string REWARD_LIST = "rewardList";

	private const string ACTIVE_REWARD_TAB = "activeRewardTab";

	private const string ACTIVE_MAP = "activeMap";

	private const string ACTIVE_NAME = "activeName";

	private const string ACTIVE_NAME_ON = "activeNameOn";

	private const string ACTIVE_REWARD_TITLE = "activeRewardTitle";

	private const string TXT_REWARD_TITLE = "txtRewardTitle";

	private const string ACTIVE_REWARD = "activeReward";

	private const string ACTIVE_LIMIT = "activeLimit";

	private const string TXT_LIMIT = "txtLimit";

	private const string CURSHOW_LIMIT = "curshowLimit";

	private const string CURTXT_LIMIT = "curtxtLimit";

	private const string CUR_TASK_TYPE_LABEL = "curTaskTypeLabel";

	private const string ON_SELECT_REWARD_TAB = "onSelectRewardTab";

	private const string ON_SELECT_TASK_TAB = "onSelectTaskTab";

	private LTabGroupBinderWrapInt m_selectTaskTabId;

	private LTableViewBinderWrapTable m_tabList;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtMap;

	private LListBinderModuleWrap<CellTaskTargetInfo> m_targetList;

	private LTextMeshProUGUIBinderWrap<string> m_txtDes;

	private GameObjectBinderWrapBool m_activeSign;

	private LTextMeshProUGUIBinderWrap<string> m_txtSign;

	private LTabGroupBinderWrapInt m_selectedRewardTabId;

	private LGridViewBinderModuleWrap<CellBasicItem> m_rewardList;

	private GameObjectBinderWrapBool m_activeRewardTab;

	private GameObjectBinderWrapBool m_activeMap;

	private GameObjectBinderWrapBool m_activeName;

	private GameObjectBinderWrapBool m_activeNameOn;

	private GameObjectBinderWrapBool m_activeRewardTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtRewardTitle;

	private GameObjectBinderWrapBool m_activeReward;

	private GameObjectBinderWrapBool m_activeLimit;

	private LTextMeshProUGUIBinderWrap<string> m_txtLimit;

	private GameObjectBinderWrapBool m_curshowLimit;

	private LTextMeshProUGUIBinderWrap<string> m_curtxtLimit;

	private LTextMeshProUGUIBinderWrap<string> m_curTaskTypeLabel;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectRewardTab;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectTaskTab;

	private UnityAction<GameObject, int, bool, CellGroupTask> m_tabList_CellGroupTask_action;

	private readonly List<CellBasicItemParams> m_rewardListData = new List<CellBasicItemParams>();

	private readonly List<CellTaskTargetInfoData> m_targetListData = new List<CellTaskTargetInfoData>();

	private readonly List<CellGroupTaskData> m_tabDatas = new List<CellGroupTaskData>();

	private readonly List<CellGroupTask> m_tabCells = new List<CellGroupTask>();

	private TableComponent<CellGroupTask> m_tabListCellGroupTaskTable;

	private const string TAB_SCROLL = "tabScroll";

	private const string REWARD_LIST_CONTENT = "rewardListContent";

	private const string ANIMATION = "animation";

	private const string CONTENT = "content";

	private LTableView m_tabScroll;

	private LGridView m_rewardListContent;

	private Animation m_animation;

	private RectTransform m_content;

	private int typeId;

	private int taskId;

	private int nodeId;

	private long stepId;

	private int curSelectedId;

	private int defaultOpenTaskId;

	private bool hasPlayedSwitchAnim;

	private LuaTable m_gameEventStore;

	private void AddtabListAction(GameObject go, int index, bool isAn, string type)
	{
		if (type == "taskGroupItem")
		{
			CellGroupTask cellGroupTask = m_tabListCellGroupTaskTable.Spawn(go);
			if (cellGroupTask != null && !m_tabCells.Contains(cellGroupTask))
			{
				m_tabCells.Add(cellGroupTask);
			}
			m_tabList_CellGroupTask_action?.Invoke(go, index, isAn, cellGroupTask);
			if (m_selectTaskTabId.bindData.obj is LTabGroup lTabGroup)
			{
				lTabGroup.SelectItemById(curSelectedId);
			}
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_tabScroll = bind.GetComponent<LTableView>("tabScroll");
		m_rewardListContent = bind.GetComponent<LGridView>("rewardListContent");
		m_animation = bind.GetComponent<Animation>("animation");
		m_content = bind.GetComponent<RectTransform>("content");
		m_selectTaskTabId = new LTabGroupBinderWrapInt("selectTaskTabId", bind);
		m_tabList = new LTableViewBinderWrapTable("tabList", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txtNameOn", bind);
		m_txtMap = new LTextMeshProUGUIBinderWrap<string>("txtMap", bind);
		m_targetList = new LListBinderModuleWrap<CellTaskTargetInfo>("targetList", bind, this);
		m_txtDes = new LTextMeshProUGUIBinderWrap<string>("txtDes", bind);
		m_activeSign = new GameObjectBinderWrapBool("activeSign", bind);
		m_txtSign = new LTextMeshProUGUIBinderWrap<string>("txtSign", bind);
		m_selectedRewardTabId = new LTabGroupBinderWrapInt("selectedRewardTabId", bind);
		m_rewardList = new LGridViewBinderModuleWrap<CellBasicItem>("rewardList", bind, this);
		m_activeRewardTab = new GameObjectBinderWrapBool("activeRewardTab", bind);
		m_activeMap = new GameObjectBinderWrapBool("activeMap", bind);
		m_activeName = new GameObjectBinderWrapBool("activeName", bind);
		m_activeNameOn = new GameObjectBinderWrapBool("activeNameOn", bind);
		m_activeRewardTitle = new GameObjectBinderWrapBool("activeRewardTitle", bind);
		m_txtRewardTitle = new LTextMeshProUGUIBinderWrap<string>("txtRewardTitle", bind);
		m_activeReward = new GameObjectBinderWrapBool("activeReward", bind);
		m_activeLimit = new GameObjectBinderWrapBool("activeLimit", bind);
		m_txtLimit = new LTextMeshProUGUIBinderWrap<string>("txtLimit", bind);
		m_curshowLimit = new GameObjectBinderWrapBool("curshowLimit", bind);
		m_curtxtLimit = new LTextMeshProUGUIBinderWrap<string>("curtxtLimit", bind);
		m_curTaskTypeLabel = new LTextMeshProUGUIBinderWrap<string>("curTaskTypeLabel", bind);
		m_onSelectRewardTab = new LTabGroupBinderWrap<UnityAction<int>>("onSelectRewardTab", bind);
		m_onSelectTaskTab = new LTabGroupBinderWrap<UnityAction<int>>("onSelectTaskTab", bind);
		m_rewardList.SetOnAddAction(OnRewardListItemAdd);
		m_targetList.SetOnAddAction(OnTargetListItemAdd);
		m_tabList_CellGroupTask_action = OnTabListItemAdd;
		m_tabListCellGroupTaskTable = AddComponent<TableComponent<CellGroupTask>>();
		m_tabList.SetOnAddAction(AddtabListAction);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_tabCells.Clear();
		m_targetList.Dispose();
		m_rewardList.Dispose();
		m_tabList.Dispose();
	}

	private void OnRewardListItemAdd(GameObject go, int index, bool isReload, CellBasicItem cell)
	{
		if (index < m_rewardListData.Count)
		{
			cell.SetDataContent(m_rewardListData.get_Item(index), index);
		}
	}

	private void OnTargetListItemAdd(GameObject go, int index, bool isReload, CellTaskTargetInfo cell)
	{
		if (index < m_targetListData.Count)
		{
			cell.SetDataContent(m_targetListData.get_Item(index), index);
		}
	}

	private void OnTabListItemAdd(GameObject go, int index, bool isReload, CellGroupTask cell)
	{
		if (index < m_tabDatas.Count)
		{
			cell.InitData(m_tabDatas.get_Item(index));
		}
	}

	public override void Created()
	{
		base.Created();
		m_gameEventStore = LuaShitManager.L_GameEventStore;
		m_onSelectRewardTab.Add = OnSelectRewardTabHandler;
		m_onSelectTaskTab.Add = OnSelectTaskTabHandler;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_gameEventStore.DoStoreListenCallFunc("gameEventSync", RefreshTaskPage);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_gameEventStore.DoStoreUnListenCallFunc("gameEventSync", RefreshTaskPage);
		m_onSelectRewardTab.Remove = OnSelectRewardTabHandler;
		m_onSelectTaskTab.Remove = OnSelectTaskTabHandler;
	}

	private void OnSelectRewardTabHandler(int tabId)
	{
		OnSelectRewardTab(tabId);
	}

	private void OnSelectTaskTabHandler(int tabId)
	{
		curSelectedId = tabId;
		for (int i = 0; i < m_tabDatas.Count; i++)
		{
			if (m_tabDatas.get_Item(i).tabId == tabId)
			{
				m_tabDatas.get_Item(i).activeRed = false;
				break;
			}
		}
		foreach (CellGroupTask tabCell in m_tabCells)
		{
			if (tabCell.tabId == tabId)
			{
				tabCell.ClearRed();
			}
		}
		RefreshTask(tabId);
		if (!hasPlayedSwitchAnim)
		{
			m_animation.Stop();
			m_animation.Play("anim_task_m2_fresh");
		}
		else
		{
			hasPlayedSwitchAnim = false;
		}
		RefreshTimeMark(tabId);
	}

	private void RefreshTaskPage()
	{
		if (typeId == 2)
		{
			RefreshTaskByType(typeId);
		}
	}

	public override void ShowTask(int typeId, bool playAnim = false)
	{
		if (RefreshTaskByType(typeId))
		{
			gameObject.SetActive(value: true);
			if (playAnim)
			{
				PlayShowAnim();
			}
			isShow = true;
		}
		else if (playAnim)
		{
			isShow = false;
		}
		else
		{
			HideTask();
		}
	}

	public override void HideTask()
	{
		isShow = false;
		gameObject.SetActive(value: false);
	}

	private void PlayShowAnim()
	{
		m_animation.Stop();
		if (isShow)
		{
			m_animation.Play("anim_task_m2_fresh");
		}
		else
		{
			m_animation.Play("anim_task_m2_switch");
		}
		hasPlayedSwitchAnim = true;
	}

	public override bool RefreshTaskByType(int typeId)
	{
		bool flag = typeId == this.typeId;
		this.typeId = typeId;
		List<int> curTaskIdsByTabType = AzurWorld.TaskMgr.GetTaskUIModule().GetCurTaskIdsByTabType(typeId);
		if (curTaskIdsByTabType == null || curTaskIdsByTabType.Count < 1)
		{
			return false;
		}
		m_tabDatas.Clear();
		for (int i = 0; i < curTaskIdsByTabType.Count; i++)
		{
			int num = curTaskIdsByTabType.get_Item(i);
			if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(num))
			{
				continue;
			}
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(num);
			bool flag2 = false;
			double num2 = 0.0;
			switch (typeId)
			{
			case 2:
			{
				if (AzurWorld.TaskMgr.TryGetTaskEndTime(num, out var endTime))
				{
					flag2 = true;
					num2 = TimeUtility.DateTimeToTimestamp(endTime);
				}
				break;
			}
			case 4:
			{
				int externParams = AzurWorld.TaskMgr.GetExternParams(num, 1);
				LuaTable luaTable = m_gameEventStore.DoFunc<int, LuaTable>("getGameEventData", externParams);
				if (luaTable != null)
				{
					flag2 = true;
					num2 = ConvertEndTimeToTimestamp(luaTable.Get<object>("end_time"));
				}
				break;
			}
			}
			(bool hasLimit, string limitTxt) tuple = AzurWorld.TaskMgr.GetTaskUIModule().TryGetTaskShortLimitTxt(num);
			bool item = tuple.hasLimit;
			string item2 = tuple.limitTxt;
			string text = string.Empty;
			List<TaskMapTriggerData> taskNodeCommonData = AzurWorld.TaskMgr.GetTaskNodeCommonData(num);
			if (taskNodeCommonData.Count > 0)
			{
				text = AzurWorld.TaskMgr.GetCityBorthData(taskNodeCommonData.get_Item(0).sceneId, taskNodeCommonData.get_Item(0).birthId, cancat: true, out var _);
			}
			Vector2 vector = (string.IsNullOrEmpty(text) ? new Vector2(217f, 0f) : new Vector2(217f, 9.4f));
			bool flag3 = flag2 && num2 - TimeUtility.NowServer <= 0.0;
			if (!flag2 || !flag3)
			{
				bool activeRed = GameUtil.GetLocalIntVal($"NewTask_{num}") != 1;
				m_tabDatas.Add(new CellGroupTaskData
				{
					tabId = num,
					txtNameOn = data.name.value,
					txtNameOff = data.name.value,
					txtMapOn = (text ?? string.Empty),
					txtMapOff = (text ?? string.Empty),
					tacking = AzurWorld.TaskMgr.GetIsTraceTask(num),
					activeRed = activeRed,
					anchoredPosNameOn = vector,
					anchoredPosNameOff = vector,
					activeLimitIcon = item,
					endTime = num2,
					showLimit = item,
					txtLimit = item2,
					typeId = this.typeId
				});
			}
		}
		foreach (CellGroupTask item3 in m_tabListCellGroupTaskTable)
		{
			item3.InitData(new CellGroupTaskData
			{
				tabId = 0
			});
		}
		if (!flag && m_tabScroll.content != null)
		{
			m_tabScroll.content.anchoredPosition = Vector2.zero;
		}
		m_tabCells.Clear();
		m_tabList.Count = m_tabDatas.Count;
		if (m_tabDatas.Count == 0)
		{
			return false;
		}
		curSelectedId = (IsTaskExist(curSelectedId, m_tabDatas) ? curSelectedId : 0);
		defaultOpenTaskId = (IsTaskExist(defaultOpenTaskId, m_tabDatas) ? defaultOpenTaskId : 0);
		int num3 = ((flag && curSelectedId != 0) ? curSelectedId : (curSelectedId = ((defaultOpenTaskId != 0) ? defaultOpenTaskId : m_tabDatas.get_Item(0).tabId)));
		defaultOpenTaskId = 0;
		m_selectTaskTabId.Value = num3;
		int offset = 0;
		for (int j = 0; j < m_tabDatas.Count; j++)
		{
			if (m_tabDatas.get_Item(j).tabId == num3)
			{
				offset = j;
				break;
			}
		}
		m_tabScroll.ReloadData(offset);
		taskId = 0;
		RefreshTask(num3);
		m_curshowLimit.Value = false;
		for (int k = 0; k < m_tabDatas.Count; k++)
		{
			CellGroupTaskData cellGroupTaskData = m_tabDatas.get_Item(k);
			if (cellGroupTaskData.tabId == num3 && cellGroupTaskData.endTime > 0.0)
			{
				RefreshTimeLimit(cellGroupTaskData.endTime);
				cellGroupTaskData.refreshRightPage = (double leftTime) =>
				{
					RefreshTimeLimit(leftTime);
				};
				m_curshowLimit.Value = true;
				break;
			}
		}
		if (TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().HasKey(this.typeId))
		{
			TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(this.typeId);
			m_curTaskTypeLabel.Value = data2.name.value;
		}
		else
		{
			m_curTaskTypeLabel.Value = string.Empty;
		}
		return true;
	}

	private bool IsTaskExist(int targetTaskId, List<CellGroupTaskData> datas)
	{
		for (int i = 0; i < datas.Count; i++)
		{
			if (datas.get_Item(i).tabId == targetTaskId)
			{
				return true;
			}
		}
		return false;
	}

	public override void RefreshTaskTraceInfo()
	{
		if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
			if (AzurWorld.TaskMgr.GetIsTraceTask(taskId))
			{
				m_txtNameOn.Value = data.name.value;
				m_activeName.Value = false;
				m_activeNameOn.Value = true;
			}
			else
			{
				m_txtName.Value = data.name.value;
				m_activeName.Value = true;
				m_activeNameOn.Value = false;
			}
		}
	}

	public override void RefreshTask(int taskId)
	{
		this.taskId = taskId;
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		RefreshTaskTraceInfo();
		nodeId = AzurWorld.TaskMgr.GetExcuteNode(taskId);
		List<TaskMapTriggerData> taskNodeCommonData = AzurWorld.TaskMgr.GetTaskNodeCommonData(taskId);
		if (taskNodeCommonData != null && taskNodeCommonData.Count > 0)
		{
			m_txtMap.Value = AzurWorld.TaskMgr.GetCityBorthData(taskNodeCommonData.get_Item(0).sceneId, taskNodeCommonData.get_Item(0).birthId, cancat: true, out var _);
		}
		else
		{
			m_txtMap.Value = string.Empty;
		}
		m_activeMap.Value = !string.IsNullOrEmpty(m_txtMap.Value);
		m_txtDes.Value = string.Empty;
		TaskInfoData taskInfoData = default;
		if (nodeId >= 0)
		{
			List<TaskInfoData> nodeInfoParam = AzurWorld.TaskMgr.GetNodeInfoParam(taskId, nodeId);
			if (nodeInfoParam != null && nodeInfoParam.Count > 0)
			{
				taskInfoData = nodeInfoParam.get_Item(0);
			}
		}
		bool flag = false;
		string text = null;
		string text2 = null;
		if (taskInfoData.conditionInfoId != 0L)
		{
			long conditionInfoId = taskInfoData.conditionInfoId;
			if (TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().HasKey(conditionInfoId))
			{
				stepId = TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetData(conditionInfoId).stepId;
				if (TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().HasKey(stepId))
				{
					flag = true;
					TDTaskStep data2 = TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(stepId);
					text = data2.sign.value;
					m_txtDes.Value = data2.desc.value;
					text2 = GetStepRewards(stepId);
				}
			}
		}
		m_activeSign.Value = !string.IsNullOrEmpty(text);
		m_txtSign.Value = text ?? string.Empty;
		string taskReward = data.taskReward;
		if (!string.IsNullOrEmpty(text2))
		{
			m_activeReward.Value = true;
			if (!string.IsNullOrEmpty(taskReward))
			{
				m_activeRewardTab.Value = true;
				m_activeRewardTitle.Value = false;
				m_selectedRewardTabId.Value = 1;
			}
			else
			{
				m_activeRewardTab.Value = false;
				m_activeRewardTitle.Value = true;
				m_txtRewardTitle.Value = TDWordsTable.GetValue("ui_task_finishstagereward");
			}
			ShowRewards(text2);
		}
		else if (!string.IsNullOrEmpty(taskReward))
		{
			m_activeReward.Value = true;
			m_activeRewardTab.Value = false;
			m_activeRewardTitle.Value = true;
			m_txtRewardTitle.Value = TDWordsTable.GetValue("ui_task_finishtotalreward");
			ShowRewards(taskReward);
		}
		else
		{
			m_activeReward.Value = false;
		}
		m_targetListData.Clear();
		m_targetList.Count = 0;
		if (flag)
		{
			List<TaskInfoData> nodeInfoParam2 = AzurWorld.TaskMgr.GetNodeInfoParam(taskId, nodeId);
			if (TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().HasKey(stepId) && TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(stepId).isLimitStep != 0)
			{
				m_activeLimit.Value = true;
				for (int i = 0; i < nodeInfoParam2.Count; i++)
				{
					if (!nodeInfoParam2.get_Item(i).isComplate)
					{
						string pageTaskNodeTargetText = AzurWorld.TaskMgr.GetTaskUIModule().GetPageTaskNodeTargetText(nodeInfoParam2.get_Item(i), showProgress: false);
						m_txtLimit.Value = TDWordsTable.GetValue("ui_task_unlock_text") + pageTaskNodeTargetText;
						break;
					}
				}
			}
			else
			{
				m_activeLimit.Value = false;
				for (int j = 0; j < nodeInfoParam2.Count; j++)
				{
					TaskInfoData taskInfoData2 = nodeInfoParam2.get_Item(j);
					string pageTaskNodeTargetText2 = AzurWorld.TaskMgr.GetTaskUIModule().GetPageTaskNodeTargetText(taskInfoData2, showProgress: true);
					m_targetListData.Add(new CellTaskTargetInfoData
					{
						txt_info = pageTaskNodeTargetText2,
						toggle_isDone = taskInfoData2.isComplate,
						isSecondary = taskInfoData2.isUnneed
					});
				}
				m_targetList.Count = m_targetListData.Count;
			}
		}
		if (parent is PageTask pageTask)
		{
			pageTask.OnShowTask(taskId);
		}
		if (taskId > 0 && taskId == AzurWorld.TaskMgr.GetTaskUIModule().GetNextTaskId())
		{
			m_txtDes.Value = data.desc.value;
		}
	}

	public override void OnSelectRewardTab(int tabId)
	{
		switch (tabId)
		{
		case 1:
			ShowRewards(GetStepRewards(stepId));
			break;
		case 2:
			if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
			{
				ShowRewards(TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).taskReward);
			}
			break;
		}
	}

	private string GetStepRewards(long stepId)
	{
		if (stepId == 0L)
		{
			return null;
		}
		if (!TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().HasKey(stepId))
		{
			return null;
		}
		return TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(stepId).rewardShow;
	}

	private void ShowRewards(string rewards)
	{
		m_rewardListData.Clear();
		if (string.IsNullOrEmpty(rewards))
		{
			m_rewardList.Count = 0;
			return;
		}
		List<RewardData> list = DataUtil.ParseRewardConfig(rewards);
		for (int i = 0; i < list.Count; i++)
		{
			RewardData rewardData = list.get_Item(i);
			m_rewardListData.Add(new CellBasicItemParams
			{
				itemType = rewardData.itemType,
				itemId = rewardData.itemId,
				itemNum = rewardData.itemNum,
				qualityLineActive = true
			});
		}
		m_rewardList.Count = m_rewardListData.Count;
		m_content.localPosition = Vector3.zero;
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_content);
	}

	public override void SetDefaultOpenTaskId(int taskId)
	{
		defaultOpenTaskId = taskId;
	}

	public override void RefreshTrace()
	{
		RefreshTaskTraceInfo();
	}

	private void RefreshTimeMark(int id)
	{
		bool item = GetTaskTimeInfo(id).timeLimit;
		m_curshowLimit.Value = false;
		for (int i = 0; i < m_tabDatas.Count; i++)
		{
			CellGroupTaskData cellGroupTaskData = m_tabDatas.get_Item(i);
			cellGroupTaskData.refreshRightPage = null;
			if (!((cellGroupTaskData.tabId == id) & item))
			{
				continue;
			}
			RefreshTimeLimit(cellGroupTaskData.endTime);
			cellGroupTaskData.refreshRightPage = (double leftTime) =>
			{
				if (leftTime - TimeUtility.NowServer <= 0.0)
				{
					RefreshTaskPage();
				}
				else
				{
					RefreshTimeLimit(leftTime);
				}
			};
			m_curshowLimit.Value = true;
		}
	}

	private void RefreshTimeLimit(double endTime)
	{
		if (typeId == 2)
		{
			m_curtxtLimit.Value = TimeUtility.LeftCountdownShow(endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		}
		else if (typeId == 4)
		{
			m_curtxtLimit.Value = TimeUtility.LeftCountdownShow(endTime, TimeUtility.LeftCountdownShowType.TWO_UNIT_WORD);
		}
	}

	private (bool timeLimit, double endTime) GetTaskTimeInfo(int taskId)
	{
		if (typeId == 2)
		{
			if (AzurWorld.TaskMgr.TryGetTaskEndTime(taskId, out var endTime))
			{
				return (timeLimit: true, endTime: TimeUtility.DateTimeToTimestamp(endTime));
			}
		}
		else if (typeId == 4)
		{
			int externParams = AzurWorld.TaskMgr.GetExternParams(taskId, 1);
			LuaTable luaTable = m_gameEventStore.DoFunc<int, LuaTable>("getGameEventData", externParams);
			if (luaTable != null)
			{
				return (timeLimit: true, endTime: ConvertEndTimeToTimestamp(luaTable.Get<object>("end_time")));
			}
		}
		return (timeLimit: false, endTime: 0.0);
	}

	private static double ConvertEndTimeToTimestamp(object endObj)
	{
		if (endObj == null)
		{
			return 0.0;
		}
		if (endObj is int num)
		{
			return num;
		}
		if (endObj is long num2)
		{
			return num2;
		}
		if (endObj is float num3)
		{
			return num3;
		}
		if (endObj is double)
		{
			return (double)endObj;
		}
		if (endObj is DateTime dateTime)
		{
			return TimeUtility.DateTimeToTimestamp(dateTime);
		}
		if (double.TryParse(endObj.ToString(), out var result))
		{
			return result;
		}
		return 0.0;
	}
}
