using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskItemUIRefreshData
{
	public bool isValid;

	public int taskId = -1;

	public int nodeId = -1;

	public bool isEndTask = true;

	public bool isInitialTaskLoad;

	public bool isRealTaskTraceStart;

	public bool isExplicitTraceTaskSelection;

	public TaskChangeStateType taskChangeReason;

	public TaskAnimType taskTraceChangeType;

	public TaskAnimState taskTraceChangeState;

	public string taskTitle = string.Empty;

	public bool hasTitleColor;

	public Color titleColor = Color.white;

	public string taskTypeIcon = string.Empty;

	public bool hasTaskTypeIcon;

	public bool hasUseForDetailTraceInfo;

	public bool needPlayTaskAnim;

	public bool playTaskUpdateAnim;

	public bool delayRequiredTargetChange;

	public bool isJustCompletetSingleTarget;

	public Dictionary<int, TaskTargetChangeType> index2Details = new Dictionary<int, TaskTargetChangeType>();

	public List<CellTaskDetailData> detailDatas = new List<CellTaskDetailData>();

	public List<int> traceList = new List<int>();

	public TaskItemClickData clickData = new TaskItemClickData();

	public bool UpdateCurrentState()
	{
		if (AzurWorld.TaskMgr.GetExcuteNode(taskId) != nodeId)
		{
			return false;
		}
		if (delayRequiredTargetChange)
		{
			return true;
		}
		if (isEndTask)
		{
			BuildLimitTaskItemUIRefreshData(taskId);
		}
		else
		{
			BuildNormalTaskItemUIRefreshData(taskId);
		}
		return true;
	}

	public TaskItemUIRefreshData BuildNormalTaskItemUIRefreshData(int taskId)
	{
		ResetBuildContent();
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return this;
		}
		isValid = true;
		this.taskId = taskId;
		nodeId = AzurWorld.TaskMgr.GetExcuteNode(taskId);
		isEndTask = false;
		FillTaskTitleData(taskId);
		FillNormalTaskDetails(taskId);
		return this;
	}

	public TaskItemUIRefreshData BuildLimitTaskItemUIRefreshData(int taskId)
	{
		ResetBuildContent();
		isValid = true;
		this.taskId = ((taskId > 0) ? taskId : (-1));
		nodeId = ((taskId > 0) ? AzurWorld.TaskMgr.GetExcuteNode(taskId) : (-1));
		isEndTask = true;
		bool taskBtnObj = IsShowTaskButton(taskId);
		if (taskId > 0)
		{
			FillTaskTitleData(taskId);
			List<int> param = AzurWorld.TaskMgr.GetTaskIsOpenCondition(taskId).param;
			for (int i = 0; i < param.Count - 1; i += 2)
			{
				if (param.get_Item(i) <= 0 || !TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetInstance().HasKey(param.get_Item(i)))
				{
					continue;
				}
				TDCommonCondition data = TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData(param.get_Item(i));
				bool flag = false;
				string taskTrace = "None";
				if (data.name == "Level")
				{
					flag = AzurWorld.playerMgr.myPlayerData.baseInfoData.level >= param.get_Item(i + 1);
					taskTrace = data.descShow.value.Replace("{playerlevel}", param.get_Item(i + 1).ToString());
				}
				else if (data.name == "CompleteTask")
				{
					flag = AzurWorld.TaskMgr.IsTaskFinish(param.get_Item(i + 1));
					if (TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(param.get_Item(i + 1)))
					{
						string value = TDBaseTable<TDTaskTable, TDTask, int>.GetData(param.get_Item(i + 1)).name.value;
						taskTrace = data.descShow.value.Replace("{name}", "[" + value + "]");
					}
				}
				if (!flag)
				{
					detailDatas.Add(new CellTaskDetailData
					{
						index = -1,
						activeDetails = false,
						hideDetailsParent = true,
						taskDetails = string.Empty,
						taskTrace = taskTrace,
						jumpId = -1,
						traceLimit = string.Empty,
						taskBtnObj = taskBtnObj,
						activeTraceLimit = false
					});
					clickData.clickType = TaskItemClickType.JumpToConfig;
					clickData.jumpId = TDGameTable.GetData("TASK_LEVEL_UNLOCK_JUMP").intVal;
					traceList.Clear();
					traceList.Add(detailDatas.Count - 1);
				}
			}
			return this;
		}
		TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(1);
		taskTitle = TDWordsTable.GetValue("notice_task_main_notask");
		hasTitleColor = true;
		titleColor = Color.white;
		if (data2.mapIcon != null && data2.mapIcon.Length != 0)
		{
			hasTaskTypeIcon = true;
			taskTypeIcon = data2.mapIcon[0];
		}
		detailDatas.Add(new CellTaskDetailData
		{
			index = -1,
			activeDetails = false,
			hideDetailsParent = true,
			taskDetails = string.Empty,
			taskTrace = TDWordsTable.GetValue("ui_task_show"),
			jumpId = -1,
			traceLimit = string.Empty,
			taskBtnObj = taskBtnObj,
			isNoTaskPlaceholder = true,
			activeTraceLimit = false
		});
		clickData.clickType = TaskItemClickType.JumpToShowTip;
		clickData.tipText = TDWordsTable.GetValue("tips_task_main_notask");
		return this;
	}

	private void ResetBuildContent()
	{
		isValid = false;
		taskId = -1;
		nodeId = -1;
		isEndTask = true;
		taskTitle = string.Empty;
		hasTitleColor = false;
		titleColor = Color.white;
		taskTypeIcon = string.Empty;
		hasTaskTypeIcon = false;
		hasUseForDetailTraceInfo = false;
		detailDatas.Clear();
		traceList.Clear();
		clickData = new TaskItemClickData();
	}

	private void FillTaskTitleData(int taskId)
	{
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		taskTitle = data.name.value;
		if (TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetInstance().HasKey(data.tabType))
		{
			TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.tabType);
			if (ColorUtility.TryParseHtmlString(NormalizeTaskItemHtmlColor(data2.detailcolor), out var color))
			{
				hasTitleColor = true;
				titleColor = color;
			}
			if (data2.mapIcon != null && data2.mapIcon.Length != 0)
			{
				hasTaskTypeIcon = true;
				taskTypeIcon = data2.mapIcon[0];
			}
		}
	}

	private void FillNormalTaskDetails(int taskId)
	{
		TaskUILogicModule taskUIModule = AzurWorld.TaskMgr.GetTaskUIModule();
		List<TraceInfoBase> list = AzurWorld.TaskMgr.GetTaskTraceInfos(taskId) ?? new List<TraceInfoBase>();
		bool flag = IsShowTaskButton(taskId);
		bool flag2 = false;
		int index = -1;
		int num = 0;
		bool flag3 = true;
		int num2 = ((list.Count > 0) ? TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData((int)list.get_Item(0).TriggerData.targetId).commonJump : (-1));
		bool flag4 = true;
		string text = string.Empty;
		int num3 = -1;
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				int commonJump = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData((int)list.get_Item(i).TriggerData.targetId).commonJump;
				if (commonJump > 0)
				{
					num++;
					index = i;
				}
				else
				{
					flag3 = false;
				}
				if (commonJump != num2)
				{
					flag4 = false;
				}
			}
			if (num == 1)
			{
				flag2 = true;
				num3 = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData((int)list.get_Item(index).TriggerData.targetId).commonJump;
				text = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData((int)list.get_Item(index).TriggerData.targetId).jumpDesc.value;
			}
			else if (flag4 & flag3)
			{
				flag2 = true;
				num3 = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData((int)list.get_Item(0).TriggerData.targetId).commonJump;
				text = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData((int)list.get_Item(0).TriggerData.targetId).jumpDesc.value;
			}
		}
		bool flag5 = ShouldSuppressDungeonOptionalDetails(taskId);
		_ = list.Count;
		int num4 = 0;
		int num5 = 0;
		for (int j = 0; j < list.Count; j++)
		{
			TraceInfoBase traceInfoBase = list.get_Item(j);
			if (!traceInfoBase.useForDetail)
			{
				continue;
			}
			num4++;
			traceInfoBase.UpdateCondition();
			TaskInfoData taskInfoData = traceInfoBase.GetTaskInfoData();
			if (taskInfoData.isComplate)
			{
				num5++;
			}
			hasUseForDetailTraceInfo = true;
			if (!flag5 || !taskInfoData.isUnneed)
			{
				string traceSceneText = traceInfoBase.GetTraceSceneText();
				string taskNodeTargetText = taskUIModule.GetTaskNodeTargetText(taskInfoData, showProgress: true);
				string text2 = ((traceInfoBase.limitText != null) ? traceInfoBase.limitText.value : string.Empty);
				bool flag6 = flag && !string.IsNullOrEmpty(traceSceneText);
				detailDatas.Add(new CellTaskDetailData
				{
					index = traceInfoBase.Index,
					taskDetails = taskNodeTargetText,
					taskTrace = traceSceneText,
					traceLimit = text2,
					jumpId = -1,
					activeTraceLimit = !string.IsNullOrEmpty(text2),
					taskBtnObj = flag6,
					isSecondary = taskInfoData.isUnneed
				});
				if (flag6)
				{
					traceList.Add(j);
				}
			}
		}
		_ = 106015;
		int count = detailDatas.Count;
		if (count > 0)
		{
			bool flag7 = count > 1;
			for (int k = 0; k < count; k++)
			{
				if (!detailDatas.get_Item(k).taskBtnObj || detailDatas.get_Item(0).taskTrace != detailDatas.get_Item(k).taskTrace)
				{
					flag7 = false;
					break;
				}
			}
			if (flag7)
			{
				string taskTrace = detailDatas.get_Item(0).taskTrace;
				int num6 = ((detailDatas.get_Item(0).index >= 0 && list.Count > 0) ? list.get_Item(0).NodeId : (-1));
				int index2 = ((detailDatas.get_Item(0).index >= 0 && list.Count > 0) ? list.get_Item(0).Index : (-1));
				for (int l = 0; l < count; l++)
				{
					detailDatas.get_Item(l).taskBtnObj = false;
					detailDatas.get_Item(l).taskTrace = null;
				}
				detailDatas.Add(new CellTaskDetailData
				{
					index = index2,
					taskBtnObj = flag,
					activeDetails = false,
					hideDetailsParent = true,
					taskTrace = (flag2 ? text : taskTrace),
					jumpId = (flag2 ? num3 : (-1))
				});
				clickData.clickType = ((!flag2) ? TaskItemClickType.JumpToMap : TaskItemClickType.JumpToConfig);
				clickData.taskId = taskId;
				clickData.nodeId = num6;
				clickData.index = index2;
				clickData.jumpId = num3;
				traceList.Clear();
				traceList.Add(detailDatas.Count - 1);
			}
			else
			{
				for (int m = 0; m < count; m++)
				{
					if (detailDatas.get_Item(m).taskBtnObj && m < list.Count)
					{
						clickData.clickType = TaskItemClickType.JumpToMap;
						clickData.taskId = taskId;
						clickData.nodeId = list.get_Item(m).NodeId;
						clickData.index = list.get_Item(m).Index;
					}
				}
				if (flag2)
				{
					int index3 = ((detailDatas.get_Item(0).index >= 0 && list.Count > 0) ? list.get_Item(0).Index : (-1));
					for (int n = 0; n < count; n++)
					{
						detailDatas.get_Item(n).taskBtnObj = false;
						detailDatas.get_Item(n).taskTrace = null;
					}
					detailDatas.Add(new CellTaskDetailData
					{
						index = index3,
						taskBtnObj = flag,
						activeDetails = false,
						hideDetailsParent = true,
						taskTrace = text,
						jumpId = num3
					});
					clickData.clickType = TaskItemClickType.JumpToConfig;
					clickData.jumpId = num3;
					traceList.Clear();
					traceList.Add(detailDatas.Count - 1);
				}
			}
		}
		if (taskUIModule.IsTaskInLimitStep(taskId) && detailDatas.Count > 1)
		{
			detailDatas.RemoveRange(0, detailDatas.Count - 1);
			string item = taskUIModule.TryGetTaskShortLimitTxt(taskId).limitTxt;
			detailDatas.get_Item(0).taskTrace = item;
			traceList.Clear();
			traceList.Add(detailDatas.Count - 1);
		}
	}

	private static bool ShouldSuppressDungeonOptionalDetails(int taskId)
	{
		if (!IsDungeonTask(taskId))
		{
			return false;
		}
		int excuteNode = AzurWorld.TaskMgr.GetExcuteNode(taskId);
		if (excuteNode <= 0)
		{
			return false;
		}
		List<TaskInfoData> nodeInfoParam = AzurWorld.TaskMgr.GetNodeInfoParam(taskId, excuteNode);
		if (nodeInfoParam == null || nodeInfoParam.Count == 0)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < nodeInfoParam.Count; i++)
		{
			TaskInfoData taskInfoData = nodeInfoParam.get_Item(i);
			if (!taskInfoData.isUnneed)
			{
				result = true;
				if (!taskInfoData.isComplate)
				{
					return false;
				}
			}
		}
		return result;
	}

	private static bool IsDungeonTask(int taskId)
	{
		if (taskId <= 0 || !TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return false;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data != null)
		{
			return data.type == 11;
		}
		return false;
	}

	private static bool IsShowTaskButton(int taskId)
	{
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return true;
		}
		return TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).tabType != 3;
	}

	private static string NormalizeTaskItemHtmlColor(string color)
	{
		if (string.IsNullOrEmpty(color))
		{
			return "#FFFFFF";
		}
		if (!color.StartsWith("#", StringComparison.Ordinal))
		{
			return "#" + color;
		}
		return color;
	}
}
