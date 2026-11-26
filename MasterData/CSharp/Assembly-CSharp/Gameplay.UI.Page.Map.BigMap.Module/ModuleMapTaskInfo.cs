using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Modules;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Module;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class ModuleMapTaskInfo : ModuleMapInfoBase
{
	private const string DESC = "desc";

	private const string REWARD_GROUP_LIST = "rewardGroupList";

	private const string TASK_INFO_LIST = "taskInfoList";

	private const string SHOW_DESC = "show_desc";

	private const string TOP = "top";

	private const string BOTTOM = "bottom";

	private LTextMeshProUGUIBinderWrap<string> m_desc;

	private LListBinderModuleWrap<CellRewardGroupInfo> m_rewardGroupList;

	private LTextMeshProUGUIBinderWrap<string> m_taskTarget;

	private LListBinderModuleWrap<CellMapTaskInfo> m_taskInfoList;

	private GameObjectBinderWrapBool m_showDesc;

	private UIBindingBinderWrap<CellMapCommonFrameTop> m_top;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string RECT_DESC = "rect_desc";

	private const string INFO_TRANS = "infoTrans";

	private const string TASK_LIST_TRANS = "taskListTrans";

	private RectTransform m_rectDesc;

	private RectTransform m_infoTrans;

	private RectTransform m_taskListTrans;

	private readonly List<CellTaskTargetInfoData> m_taskInfos = new List<CellTaskTargetInfoData>();

	private readonly List<CellRewardGroupInfoData> m_rewardGroups = new List<CellRewardGroupInfoData>();

	private TableComponent<CellRewardGroupInfo> m_rewardGroupTable;

	private TaskStore m_taskStore;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectDesc = bind.GetComponent<RectTransform>("rect_desc");
		m_infoTrans = bind.GetComponent<RectTransform>("infoTrans");
		m_taskListTrans = bind.GetComponent<RectTransform>("taskListTrans");
		m_desc = new LTextMeshProUGUIBinderWrap<string>("desc", bind);
		m_rewardGroupList = new LListBinderModuleWrap<CellRewardGroupInfo>("rewardGroupList", bind, this);
		m_taskInfoList = new LListBinderModuleWrap<CellMapTaskInfo>("taskInfoList", bind, this);
		m_showDesc = new GameObjectBinderWrapBool("show_desc", bind);
		m_top = new UIBindingBinderWrap<CellMapCommonFrameTop>("top", bind, this);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_taskInfoList.Dispose();
		m_rewardGroupList.Dispose();
		m_top.Dispose();
		m_bottom.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_taskStore = StoreManager.GetStore<TaskStore>();
		m_rewardGroupTable = AddComponent<TableComponent<CellRewardGroupInfo>>();
		m_taskInfoList.SetOnAddAction(OnAddTaskInfoItem);
		m_rewardGroupList.SetOnAddAction(OnAddRewardGroupItem);
	}

	public override void InitModule()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.SetCurrentTracedTask, OnRefreshTraceState);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.SetCurrentTracedTask, OnRefreshTraceState);
		RefreshView();
	}

	public override void OnClose()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.SetCurrentTracedTask, OnRefreshTraceState);
		m_taskInfos.Clear();
		m_rewardGroups.Clear();
		base.OnClose();
	}

	public override void Destroy()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.SetCurrentTracedTask, OnRefreshTraceState);
		base.Destroy();
	}

	private void RefreshView()
	{
		if (Node is MapTaskNode { id: var id } mapTaskNode && TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(id))
		{
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(id);
			RefreshTaskMapIcon(mapTaskNode);
			m_desc.Value = mapTaskNode.desc;
			m_showDesc.Value = !string.IsNullOrEmpty(mapTaskNode.desc);
			if (m_showDesc.Value && m_rectDesc != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectDesc);
			}
			int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(id);
			long taskStepId = AzurWorld.TaskMgr.GetTaskStepId(id, excuteNode);
			List<TaskInfoData> nodeInfoParam = AzurWorld.TaskMgr.GetNodeInfoParam(id, excuteNode);
			RefreshDescription(taskStepId);
			RefreshRewardGroups(id, excuteNode, taskStepId, nodeInfoParam);
			RefreshTaskInfos(nodeInfoParam);
			RefreshButtonState(data.type, id);
			if (m_taskListTrans != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_taskListTrans);
			}
			if (m_infoTrans != null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_infoTrans);
			}
		}
	}

	private void RefreshDescription(long stepId)
	{
		if (stepId > 0 && TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().HasKey(stepId))
		{
			m_desc.Value = TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(stepId).desc.value;
		}
	}

	private void RefreshRewardGroups(int taskId, int nodeId, long stepId, List<TaskInfoData> infos)
	{
		m_rewardGroups.Clear();
		CellRewardGroupInfoData taskSubmitRewardGroup = GetTaskSubmitRewardGroup(taskId, nodeId, infos);
		if (taskSubmitRewardGroup.rewards != null && taskSubmitRewardGroup.rewards.Count > 0)
		{
			m_rewardGroups.Add(taskSubmitRewardGroup);
		}
		if (stepId > 0 && TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().HasKey(stepId))
		{
			string rewardShow = TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(stepId).rewardShow;
			List<CellRewardGroupItemData> list = BuildRewardParamsByRewardShow(rewardShow);
			if (list.Count > 0)
			{
				m_rewardGroups.Add(new CellRewardGroupInfoData
				{
					desc = TDWordsTable.GetValue("ui_period_13"),
					rewards = list
				});
			}
		}
		if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			List<CellRewardGroupItemData> list2 = BuildRewardParamsByRewardShow(TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).taskReward);
			if (list2.Count > 0)
			{
				m_rewardGroups.Add(new CellRewardGroupInfoData
				{
					desc = TDWordsTable.GetValue("ui_period_14"),
					rewards = list2
				});
			}
		}
		m_rewardGroupList.Count = m_rewardGroups.Count;
	}

	private void RefreshTaskInfos(List<TaskInfoData> infos)
	{
		m_taskInfos.Clear();
		if (infos != null)
		{
			for (int i = 0; i < infos.Count; i++)
			{
				TaskInfoData taskInfoData = infos.get_Item(i);
				string mapTaskNodeTargetText = AzurWorld.TaskMgr.GetTaskUIModule().GetMapTaskNodeTargetText(taskInfoData, showProgress: true);
				bool isComplate = taskInfoData.isComplate;
				bool isUnneed = taskInfoData.isUnneed;
				Color color = default;
				Color color2 = default;
				ColorUtility.TryParseHtmlString("#ffa200", out color);
				ColorUtility.TryParseHtmlString("#ffa200", out color2);
				if (isComplate)
				{
					ColorUtility.TryParseHtmlString(isUnneed ? "#8fb9b9" : "#ffa200", out color2);
				}
				else
				{
					ColorUtility.TryParseHtmlString(isUnneed ? "#bad2d1" : "#fdd275", out color);
				}
				string desc = (isComplate ? ("<s>" + mapTaskNodeTargetText + "</s>") : mapTaskNodeTargetText);
				m_taskInfos.Add(new CellTaskTargetInfoData
				{
					desc = desc,
					colorUndone = color,
					colorDone = color2,
					goUndone = !isComplate,
					goDone = isComplate
				});
			}
		}
		m_taskInfoList.Count = m_taskInfos.Count;
	}

	private void RefreshButtonState(int taskType, int taskId)
	{
		switch (taskType)
		{
		case 3:
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Single,
				PrimaryText = TDWordsTable.GetValue("ui_shortcut_text_goto"),
				SecondaryText = string.Empty,
				OnClickPrimary = OnClickGoto,
				OnClickSecondary = null
			});
			break;
		case 1:
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Single,
				PrimaryText = TDWordsTable.GetValue("ui_shortcut_text_goto"),
				SecondaryText = string.Empty,
				OnClickPrimary = OnClickLongGoto,
				OnClickSecondary = null
			});
			break;
		default:
		{
			bool isTraceTask = AzurWorld.TaskMgr.GetIsTraceTask(taskId);
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Double,
				PrimaryText = TDWordsTable.GetValue("ui_shortcut_text_goto"),
				SecondaryText = (isTraceTask ? TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05") : TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04")),
				OnClickPrimary = OnClickGoto,
				OnClickSecondary = OnClickTrace
			});
			break;
		}
		}
	}

	private void OnClickTrace()
	{
		if (Node is MapTaskNode mapTaskNode)
		{
			if (AzurWorld.TaskMgr.GetIsTraceTask(mapTaskNode.id))
			{
				m_taskStore?.DisposeTraceTask(mapTaskNode.id);
			}
			else
			{
				m_taskStore?.SetTraceTask(mapTaskNode.id);
			}
		}
	}

	private void OnClickGoto()
	{
		pageBigMap?.TeleportNodeLogic();
	}

	private void OnClickLongGoto()
	{
		pageBigMap?.TeleportNodeLogic();
	}

	private void OnRefreshTraceState(ETaskEvent type, VarList arg)
	{
		if (Node is MapTaskNode mapTaskNode && TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(mapTaskNode.id))
		{
			RefreshButtonState(TDBaseTable<TDTaskTable, TDTask, int>.GetData(mapTaskNode.id).type, mapTaskNode.id);
		}
	}

	private void RefreshTaskMapIcon(MapTaskNode taskNode)
	{
		taskNode.RefreshMapIconByAcceptState();
		if (!string.IsNullOrEmpty(taskNode.iconBg))
		{
			m_top.Value.SetIconBg(taskNode.iconBg);
		}
		else
		{
			m_top.Value.SetIconBg(string.Empty);
		}
		m_top.Value.SetData(new MapCommonFrameTopData
		{
			IconPath = (taskNode.iconPath ?? string.Empty),
			Name = (taskNode.name ?? string.Empty),
			Site = taskNode.mapAreaName
		});
	}

	private void OnAddTaskInfoItem(GameObject go, int index, bool isAnim, CellMapTaskInfo cell)
	{
		if (cell != null && index >= 0 && index < m_taskInfos.Count)
		{
			cell.SetDataContent(m_taskInfos.get_Item(index), index);
		}
	}

	private void OnAddRewardGroupItem(GameObject go, int index, bool isAnim, CellRewardGroupInfo c)
	{
		if (!(go == null) && index >= 0 && index < m_rewardGroups.Count)
		{
			m_rewardGroupTable.Spawn(go, index)?.SetDataContent(m_rewardGroups.get_Item(index), index);
		}
	}

	private CellRewardGroupInfoData GetTaskSubmitRewardGroup(int taskId, int nodeId, List<TaskInfoData> infos)
	{
		CellRewardGroupInfoData result = new CellRewardGroupInfoData
		{
			desc = string.Empty,
			rewards = null
		};
		if (infos == null || infos.Count <= 0)
		{
			return result;
		}
		for (int i = 0; i < infos.Count; i++)
		{
			infos.get_Item(i);
			TaskMapTriggerData taskNodeCommonData = AzurWorld.TaskMgr.GetTaskNodeCommonData(taskId, nodeId, i);
			int num = (int)((taskNodeCommonData != null) ? taskNodeCommonData.targetId : 0);
			if (num == 0)
			{
				continue;
			}
			TaskSubmitEventData taskSubmitEventData = AzurWorld.TaskMgr.GetTaskSubmitEventData(taskId, nodeId, num);
			if (taskSubmitEventData?.itemDatas == null || taskSubmitEventData.itemDatas.Count == 0)
			{
				continue;
			}
			List<CellRewardGroupItemData> list = new List<CellRewardGroupItemData>();
			for (int j = 0; j < taskSubmitEventData.itemDatas.Count; j++)
			{
				TaskSubItemData taskSubItemData = taskSubmitEventData.itemDatas.get_Item(j);
				if (taskSubItemData != null && taskSubItemData.itemId != 0 && taskSubItemData.count > 0)
				{
					int ownItemNum = GetOwnItemNum((int)taskSubmitEventData.itemBigType, taskSubItemData.itemId);
					list.Add(new CellRewardGroupItemData
					{
						itemType = (int)taskSubmitEventData.itemBigType,
						itemId = taskSubItemData.itemId,
						itemNum = 0,
						itemNumTxt = $"{ownItemNum}/{taskSubItemData.count}"
					});
				}
			}
			if (list.Count > 0)
			{
				result.desc = GetTaskSubmitRewardDesc(taskSubmitEventData);
				result.rewards = list;
				return result;
			}
		}
		return result;
	}

	private string GetTaskSubmitRewardDesc(TaskSubmitEventData submitData)
	{
		if (submitData == null)
		{
			return string.Empty;
		}
		long conditionInfoId = submitData.conditionInfoId;
		if (conditionInfoId == 0L || !TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().HasKey(conditionInfoId))
		{
			return string.Empty;
		}
		return TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetData(conditionInfoId).desc.value;
	}

	private List<CellRewardGroupItemData> BuildRewardParamsByRewardShow(string rewardShow)
	{
		List<CellRewardGroupItemData> list = new List<CellRewardGroupItemData>();
		if (string.IsNullOrEmpty(rewardShow))
		{
			return list;
		}
		List<RangeRewardData> list2 = DataUtil.ParseRangeRewardConfig(rewardShow);
		for (int i = 0; i < list2.Count; i++)
		{
			RangeRewardData rangeRewardData = list2.get_Item(i);
			list.Add(new CellRewardGroupItemData
			{
				itemType = rangeRewardData.itemType,
				itemId = rangeRewardData.itemId,
				itemNum = 0,
				itemNumTxt = rangeRewardData.itemNumTxt
			});
		}
		return list;
	}

	private int GetOwnItemNum(int itemType, int itemId)
	{
		if (itemType == 20)
		{
			return AzurWorld.TaskMgr.GetTaskUIModule().GetTaskPropNum(itemId);
		}
		if (!Enum.IsDefined(typeof(EItemType), itemType))
		{
			return AzurWorld.BagMgr.getItemNumByItemId(itemId);
		}
		List<GenericItemInfo> list = new List<GenericItemInfo>();
		ItemHelper.GetItemsByItemIds(list, (EItemType)itemType, new List<int> { itemId });
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			num += ((list.get_Item(i).itemNum <= 0) ? 1 : list.get_Item(i).itemNum);
		}
		return num;
	}
}
