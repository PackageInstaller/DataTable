using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Lens.Framework;
using Lens.Gameplay.Login;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class TaskStore : BaseStore
{
	private class TaskListComparer : IComparer<Task>
	{
		private readonly TaskStore m_store;

		public TaskListComparer(TaskStore store)
		{
			m_store = store;
		}

		public int Compare(Task x, Task y)
		{
			int num = (m_store.traceTaskList.Contains(x.taskId) ? 1 : 0);
			int num2 = (m_store.traceTaskList.Contains(y.taskId) ? 1 : 0);
			if (num != num2)
			{
				return num.CompareTo(num2);
			}
			TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(x.taskId);
			if (data == null)
			{
				return 0;
			}
			TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(y.taskId);
			if (data2 == null)
			{
				return 0;
			}
			if (data.type == data2.type)
			{
				return data.id.CompareTo(data2.id);
			}
			m_store.m_TaskTypeConfigPriorityDic.TryGetValue(data.type, out var value);
			m_store.m_TaskTypeConfigPriorityDic.TryGetValue(data2.type, out var value2);
			value = ((value == 0) ? 9999 : value);
			value2 = ((value2 == 0) ? 9999 : value2);
			if (value == value2)
			{
				return data.id.CompareTo(data2.id);
			}
			return value2.CompareTo(value);
		}
	}

	private List<WorldRewardData> m_rewardList = new List<WorldRewardData>();

	private readonly Dictionary<string, Action> m_pendingTaskClientReportRetries = new Dictionary<string, Action>();

	private bool m_taskClientReportRetryListening;

	private bool m_taskClientReportWaitingForWorld;

	private List<Task> m_executeTaskList = new List<Task>();

	private Dictionary<int, Task> m_executeTaskDic = new Dictionary<int, Task>();

	private Dictionary<int, int> m_TaskPriorityDic = new Dictionary<int, int>();

	private TaskListComparer m_taskListComparer;

	private List<Task> m_overTask = new List<Task>();

	private HashSetList<int> m_finishTask = new HashSetList<int>();

	private HashSetList<int> m_needRefrshTask = new HashSetList<int>();

	private List<int> m_tempParamList = new List<int>(32);

	private List<TaskItem> m_taskItemList = new List<TaskItem>();

	private Dictionary<int, StochasticTaskAreaInfo> m_stochasticTaskAreas = new Dictionary<int, StochasticTaskAreaInfo>();

	private List<int> m_hasFinalTimeTaskList = new List<int>();

	private List<int> m_delTaskIds = new List<int>();

	private List<int> m_tempToDelTaskList = new List<int>();

	private Dictionary<int, int> m_TaskTypeConfigPriorityDic;

	private int nextMainTaskId;

	private uint[] m_latestServerNewTaskIds;

	private HashSetList<int> m_latestServerDeletedTracedTaskIds = new HashSetList<int>();

	private bool m_executeTaskAddedInSync;

	private int m_prevNextMainIdForHud;

	public HashSetList<int> traceTaskList { get; private set; } = new HashSetList<int>();

	public int highestPriorityTraceTask { get; private set; }

	public override void Initialize()
	{
		m_taskListComparer = new TaskListComparer(this);
		nextMainTaskId = -1;
	}

	public override void Clear()
	{
		ClearForFullReconnect();
		m_TaskTypeConfigPriorityDic?.Clear();
		m_TaskTypeConfigPriorityDic = null;
	}

	public void ClearForFullReconnect()
	{
		ClearTaskClientReportRetries();
		m_hasFinalTimeTaskList.Clear();
		m_executeTaskList.Clear();
		m_executeTaskDic.Clear();
		m_TaskPriorityDic.Clear();
		m_overTask.Clear();
		m_finishTask.Clear();
		m_needRefrshTask.Clear();
		m_taskItemList.Clear();
		m_stochasticTaskAreas.Clear();
		traceTaskList.Clear();
		m_latestServerNewTaskIds = null;
		m_latestServerDeletedTracedTaskIds.Clear();
		highestPriorityTraceTask = -1;
		nextMainTaskId = -1;
	}

	public int GetTaskNodeProgressValue(int taskId, int nodeId, int index = 0)
	{
		Task executeTaskById = GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return 0;
		}
		if (executeTaskById.nodes.TryGetValue(nodeId, out var value))
		{
			if (value.nodeValues.IndexOutOfList(index))
			{
				MJLog.LogError("[TaskExec][Sync] 获取数据的时候,任务节点内没有任何进度相关的数据,建议检查一下配置!以及前后端是否数据一致! 任务Id:{0},节点Id{1},第{2}个", taskId, nodeId, index);
				return 0;
			}
			return value.nodeValues.SafeGetData(index);
		}
		return 0;
	}

	public bool IsExecuteTask(int taskId)
	{
		return GetExecuteTaskById(taskId) != null;
	}

	public bool IsFinishTask(int taskId)
	{
		if (GetExecuteTaskById(taskId) == null)
		{
			return m_finishTask.Contains(taskId);
		}
		return false;
	}

	public Task GetExecuteTaskById(int taskId)
	{
		m_executeTaskDic.TryGetValue(taskId, out var value);
		return value;
	}

	public void GetExecuteTaskIdList(List<int> result, bool isClear = true)
	{
		if (result != null)
		{
			if (isClear)
			{
				result.Clear();
			}
			for (int i = 0; i < m_executeTaskList.Count; i++)
			{
				Task task = m_executeTaskList.get_Item(i);
				result.Add(task.taskId);
			}
		}
	}

	public void GetHasFinalTimeTaskIdList(List<int> result, bool isClear = true)
	{
		if (result != null)
		{
			if (isClear)
			{
				result.Clear();
			}
			result.AddRange(m_hasFinalTimeTaskList);
		}
	}

	public int GetTaskPriority(int taskId)
	{
		m_TaskPriorityDic.TryGetValue(taskId, out var value);
		return value;
	}

	public Dictionary<int, int> GetTaskPriorityDic()
	{
		return m_TaskPriorityDic;
	}

	public bool GetIsTraceTask(int taskId)
	{
		return traceTaskList.Contains(taskId);
	}

	public void GetIsTraceTaskList(List<int> result)
	{
		result?.AddRange(traceTaskList);
	}

	public void GetExecuteTaskNodeIdList(int taskId, List<int> result, bool isClear = true)
	{
		if (result == null)
		{
			return;
		}
		if (isClear)
		{
			result.Clear();
		}
		Task executeTaskById = GetExecuteTaskById(taskId);
		if (executeTaskById == null || executeTaskById.nodes.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<int, TaskNode> node in executeTaskById.nodes)
		{
			int key = node.Key;
			result.Add(key);
		}
	}

	public void GetFinishTaskIdList(List<int> result, bool isClear = true)
	{
		if (result == null)
		{
			return;
		}
		if (isClear)
		{
			result.Clear();
			result.AddRange(m_finishTask);
			return;
		}
		for (int i = 0; i < m_finishTask.Count; i++)
		{
			int item = m_finishTask[i];
			result.Add(item);
		}
	}

	public bool GetTaskNodeBeforIsFinish(int taskId, int nodeId)
	{
		Task executeTaskById = GetExecuteTaskById(taskId);
		if (executeTaskById == null || executeTaskById.nodes == null || !executeTaskById.nodes.ContainsKey(nodeId))
		{
			return false;
		}
		TaskNode taskNode = executeTaskById.nodes.get_Item(nodeId);
		if (taskNode == null)
		{
			return true;
		}
		if (executeTaskById.finishNodes != null && executeTaskById.finishNodes.Contains(nodeId))
		{
			return true;
		}
		return taskNode.clientBefore;
	}

	public bool GetTaskNodeIsFinish(int taskId, int nodeId)
	{
		Task executeTaskById = GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return true;
		}
		if (executeTaskById.finishNodes == null)
		{
			return false;
		}
		return executeTaskById.finishNodes.Contains(nodeId);
	}

	public void GetTaskItemList(List<TaskItem> result, bool isClear = true)
	{
		if (isClear)
		{
			result.Clear();
		}
		result.AddRange(m_taskItemList);
	}

	public void GetTaskEnemiesShowEntity(int taskId, long createNpcId, List<int> result)
	{
		Task executeTaskById = GetExecuteTaskById(taskId);
		result.Clear();
		if (executeTaskById == null || !executeTaskById.worldObjData.TryGetValue(TaskDerivedIdUtility.ToServerId(createNpcId), out var value))
		{
			return;
		}
		uint[] array = (value.expand_data?.battleGroup)?.worldIndexes;
		if (array != null && array.Length != 0)
		{
			for (int i = 0; i < array.Length; i++)
			{
				int item = (int)array[i];
				result.Add(item);
			}
		}
	}

	public bool CheckTaskEnemiesIsCreate(int taskId, long createNpcId)
	{
		Task executeTaskById = GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return false;
		}
		if (executeTaskById.worldObjData.TryGetValue(TaskDerivedIdUtility.ToServerId(createNpcId), out var value))
		{
			if (value.complete)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	public bool IsEntityComplate(int taskId, int nodeId, int index)
	{
		Task executeTaskById = GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return false;
		}
		if (!executeTaskById.nodes.TryGetValue(nodeId, out var value))
		{
			return false;
		}
		if (value.clientAfters.IndexOutOfList(index))
		{
			return false;
		}
		return value.clientAfters.SafeGetDataSlient(index, defValue: false);
	}

	public int GetEntityComplateValue(int taskId, int nodeId, int index)
	{
		Task executeTaskById = GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return 0;
		}
		if (!executeTaskById.nodes.TryGetValue(nodeId, out var value))
		{
			if (executeTaskById.finishNodes != null && executeTaskById.finishNodes.Contains(nodeId))
			{
				return int.MaxValue;
			}
			return 0;
		}
		if (value.nodeValues.IndexOutOfList(index))
		{
			return 0;
		}
		return value.nodeValues.SafeGetDataSlient(index, 0);
	}

	public int GetNextMainId()
	{
		int num = 0;
		if (nextMainTaskId > 0 && StoreManager.GetStore<TaskStore>().IsFinishTask(nextMainTaskId))
		{
			return 0;
		}
		num = nextMainTaskId;
		if (num > 0 && TDTaskTable.IsHasTask(num) && !TaskHelper.IsTaskValidInCurrentReviewMode(TDBaseTable<TDTaskTable, TDTask, int>.GetData(num).isReviewMode_tishen))
		{
			return 0;
		}
		return num;
	}

	public void ReqFractalSetp(int eventId, int taskId, int arg, int uniKey, int count, OnNetMsgCallback callback = null)
	{
		CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
		cSClientBehaviourRecord.key = (uint)eventId;
		cSClientBehaviourRecord.args = new uint[4]
		{
			(uint)taskId,
			(uint)arg,
			(uint)uniKey,
			(uint)count
		};
		callback = WrapTaskReportCallback(eventId, taskId, cSClientBehaviourRecord.args, callback);
		NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord, callback, isMask: false);
	}

	public void ReqDoTaskIndexStep(int eventId, int arg, int taskId, int nodeId, int index, OnNetMsgCallback callback = null)
	{
		CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
		cSClientBehaviourRecord.key = (uint)eventId;
		cSClientBehaviourRecord.args = new uint[5]
		{
			(uint)arg,
			(uint)taskId,
			(uint)nodeId,
			(uint)index,
			1u
		};
		callback = WrapTaskReportCallback(eventId, taskId, cSClientBehaviourRecord.args, callback);
		NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord, callback, isMask: false);
	}

	public void ReqDoTaskIndexStepCount(int eventId, int taskId, int nodeId, int index, int count, OnNetMsgCallback callback = null)
	{
		CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
		cSClientBehaviourRecord.key = (uint)eventId;
		cSClientBehaviourRecord.args = new uint[4]
		{
			(uint)taskId,
			(uint)nodeId,
			(uint)index,
			(uint)count
		};
		callback = WrapTaskReportCallback(eventId, taskId, cSClientBehaviourRecord.args, callback);
		NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord, callback, isMask: false);
	}

	public void ReqDoTaskStep(int eventId, int arg, int taskId, OnNetMsgCallback callback = null)
	{
		CSClientBehaviourRecord cSClientBehaviourRecord = ProtoFactory.Get<CSClientBehaviourRecord>();
		cSClientBehaviourRecord.key = (uint)eventId;
		cSClientBehaviourRecord.args = new uint[2]
		{
			(uint)arg,
			1u
		};
		callback = WrapTaskReportCallback(eventId, taskId, cSClientBehaviourRecord.args, callback);
		NetManager.SendMessage(CSProtoIDType.CSProtoClientBehaviourRecord, cSClientBehaviourRecord, callback, isMask: false);
	}

	public void ReqGetTaskAccept(int taskId, OnNetMsgCallback callback = null)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)taskId;
		NetManager.SendMessage(CSProtoIDType.CSProtoTaskAccept, cSUint, callback, isMask: false);
	}

	public static void ReqGetTaskAcceptLua(int taskId, OnNetMsgCallback callback = null)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)taskId;
		NetManager.SendMessage(CSProtoIDType.CSProtoTaskAccept, cSUint, callback, isMask: false);
	}

	public void ReqReceiveTaskReward(int taskId, OnNetMsgCallback callback = null)
	{
		CSUint32 cSUint = ProtoFactory.Get<CSUint32>();
		cSUint.u32 = (uint)taskId;
		NetManager.SendMessage(CSProtoIDType.CSProtoTaskFinish, cSUint, (int errorCode, object rspData) =>
		{
			if (callback != null)
			{
				callback(errorCode, rspData);
			}
			if (errorCode == 0)
			{
				TriggerGuideParamEventArgs e = ClassManager.Get<TriggerGuideParamEventArgs>();
				e.guideParams.Add(new GuideParam
				{
					type = 1001,
					param = taskId.ToString()
				});
				ExternalManager.DispatchEvent(EExternalEventType.TriggerGuideById, e);
				ClassManager.Free(e);
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskFinished, VarList.Get() < taskId);
				if (rspData != null && rspData is Rewards { rewards: not null } rewards && rewards.rewards.Count > 0)
				{
					WorldHelper.GetRewardData(rewards, m_rewardList);
					TaskRewardToastFilter.RemoveHiddenTaskRewardToasts(taskId, m_rewardList);
					if (m_rewardList.Count != 0)
					{
						WorldAdapter.ShowCommonRewards(m_rewardList, (int)rewards.src);
					}
				}
			}
		}, isMask: false);
	}

	public void ReqTaskClientTrace(int taskId, bool isTrace, OnNetMsgCallback callback = null)
	{
		CSTaskTrace cSTaskTrace = ProtoFactory.Get<CSTaskTrace>();
		cSTaskTrace.taskId = (uint)taskId;
		cSTaskTrace.isTrace = isTrace;
		NetManager.SendMessage(CSProtoIDType.CSProtoTaskClientTrace, cSTaskTrace, callback, isMask: false);
	}

	public void ReqTaskClientBeforeSave(int taskId, int nodeId, OnNetMsgCallback callback = null)
	{
		if (GetTaskNodeBeforIsFinish(taskId, nodeId))
		{
			return;
		}
		Action retry = () =>
		{
			if (CanRetryTaskClientReport(CSProtoIDType.CSProtoTaskClientBefore, taskId, nodeId))
			{
				ReqTaskClientBeforeSave(taskId, nodeId, callback);
			}
		};
		if (TryDeferTaskClientReport(CSProtoIDType.CSProtoTaskClientBefore, taskId, nodeId, retry))
		{
			return;
		}
		CSTaskClientBefore cSTaskClientBefore = ProtoFactory.Get<CSTaskClientBefore>();
		cSTaskClientBefore.taskId = (uint)taskId;
		cSTaskClientBefore.nodeId = (uint)nodeId;
		NetManager.SendMessage(CSProtoIDType.CSProtoTaskClientBefore, cSTaskClientBefore, (int errorCode, object rspData) =>
		{
			if (!TrySuspendTaskClientReport(errorCode, CSProtoIDType.CSProtoTaskClientBefore, taskId, nodeId, retry))
			{
				callback?.Invoke(errorCode, rspData);
			}
		}, isMask: false);
	}

	public void ReqTaskClientBeforeSave(List<Tuple<int, int>> taskParams, OnNetMsgCallback callback = null)
	{
		CSTaskClientParam cSTaskClientParam = ProtoFactory.Get<CSTaskClientParam>();
		for (int i = 0; i < taskParams.Count; i++)
		{
			TaskClientParam taskClientParam = ProtoFactory.Get<TaskClientParam>();
			taskClientParam.taskId = (uint)taskParams.get_Item(i).Item1;
			taskClientParam.nodeId = (uint)taskParams.get_Item(i).Item2;
			cSTaskClientParam.taskParams.Add(taskClientParam);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiTaskClientBefore, cSTaskClientParam, (int errorCode, object rspData) =>
		{
			if (callback != null)
			{
				callback(errorCode, rspData);
			}
		}, isMask: false);
	}

	public void ReqTaskClientAfterSave(int taskId, int nodeId, OnNetMsgCallback callback = null)
	{
		Action retry = () =>
		{
			if (CanRetryTaskClientReport(CSProtoIDType.CSProtoTaskClientAfter, taskId, nodeId))
			{
				ReqTaskClientAfterSave(taskId, nodeId, callback);
			}
		};
		if (TryDeferTaskClientReport(CSProtoIDType.CSProtoTaskClientAfter, taskId, nodeId, retry))
		{
			return;
		}
		CSTaskClientAfter cSTaskClientAfter = ProtoFactory.Get<CSTaskClientAfter>();
		cSTaskClientAfter.taskId = (uint)taskId;
		cSTaskClientAfter.nodeId = (uint)nodeId;
		NetManager.SendMessage(CSProtoIDType.CSProtoTaskClientAfter, cSTaskClientAfter, (int errorCode, object rspData) =>
		{
			if (!TrySuspendTaskClientReport(errorCode, CSProtoIDType.CSProtoTaskClientAfter, taskId, nodeId, retry))
			{
				if (callback != null)
				{
					callback(errorCode, rspData);
				}
				if (errorCode == 0 && rspData != null && rspData is Rewards { rewards: not null } rewards && rewards.rewards.Count > 0)
				{
					WorldHelper.GetRewardData(rewards, m_rewardList);
					TaskRewardToastFilter.RemoveHiddenTaskRewardToasts(taskId, nodeId, m_rewardList);
					if (m_rewardList.Count != 0)
					{
						WorldAdapter.ShowCommonRewards(m_rewardList, (int)rewards.src);
					}
				}
			}
		}, isMask: false);
	}

	public void ReqTaskClientAfterSave(List<Tuple<int, int>> taskParams, OnNetMsgCallback callback = null)
	{
		CSTaskClientParam cSTaskClientParam = ProtoFactory.Get<CSTaskClientParam>();
		for (int i = 0; i < taskParams.Count; i++)
		{
			TaskClientParam taskClientParam = ProtoFactory.Get<TaskClientParam>();
			taskClientParam.taskId = (uint)taskParams.get_Item(i).Item1;
			taskClientParam.nodeId = (uint)taskParams.get_Item(i).Item2;
			cSTaskClientParam.taskParams.Add(taskClientParam);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiTaskClientAfter, cSTaskClientParam, (int errorCode, object rspData) =>
		{
			if (callback != null)
			{
				callback(errorCode, rspData);
			}
			if (errorCode == 0 && rspData != null && rspData is Rewards { rewards: not null } rewards && rewards.rewards.Count > 0)
			{
				WorldHelper.GetRewardData(rewards, m_rewardList);
				TaskRewardToastFilter.RemoveHiddenTaskRewardToasts(taskParams, m_rewardList);
				if (m_rewardList.Count != 0)
				{
					WorldAdapter.ShowCommonRewards(m_rewardList, (int)rewards.src);
				}
			}
		}, isMask: false);
	}

	public void ReqTaskClientCondAfterSave(int taskId, int nodeId, List<int> indexs, OnNetMsgCallback callback = null)
	{
		List<int> retryIndexes = new List<int>(indexs);
		Action retry = () =>
		{
			if (CanRetryTaskClientReport(CSProtoIDType.CSProtoTaskClientCondAfter, taskId, nodeId))
			{
				ReqTaskClientCondAfterSave(taskId, nodeId, retryIndexes, callback);
			}
		};
		if (TryDeferTaskClientReport(CSProtoIDType.CSProtoTaskClientCondAfter, taskId, nodeId, retry))
		{
			return;
		}
		CSTaskClientCondAfter cSTaskClientCondAfter = ProtoFactory.Get<CSTaskClientCondAfter>();
		cSTaskClientCondAfter.taskId = (uint)taskId;
		cSTaskClientCondAfter.nodeId = (uint)nodeId;
		cSTaskClientCondAfter.indexes = new uint[indexs.Count];
		for (int num = 0; num < indexs.Count; num++)
		{
			cSTaskClientCondAfter.indexes[num] = (uint)indexs.get_Item(num);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoTaskClientCondAfter, cSTaskClientCondAfter, (int errorCode, object rspData) =>
		{
			if (!TrySuspendTaskClientReport(errorCode, CSProtoIDType.CSProtoTaskClientCondAfter, taskId, nodeId, retry))
			{
				callback?.Invoke(errorCode, rspData);
			}
		}, isMask: false);
	}

	public void ReqTaskClientCondAfterSave(List<Tuple<int, int, List<int>>> taskParams, OnNetMsgCallback callback = null)
	{
		CSTaskClientParam cSTaskClientParam = ProtoFactory.Get<CSTaskClientParam>();
		for (int i = 0; i < taskParams.Count; i++)
		{
			TaskClientParam taskClientParam = ProtoFactory.Get<TaskClientParam>();
			taskClientParam.taskId = (uint)taskParams.get_Item(i).Item1;
			taskClientParam.nodeId = (uint)taskParams.get_Item(i).Item2;
			taskClientParam.indexes = new uint[taskParams.get_Item(i).Item3.Count];
			for (int j = 0; j < taskParams.get_Item(i).Item3.Count; j++)
			{
				taskClientParam.indexes[j] = (uint)taskParams.get_Item(i).Item3.get_Item(j);
			}
			cSTaskClientParam.taskParams.Add(taskClientParam);
		}
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiTaskClientCondAfter, cSTaskClientParam, (int errorCode, object rspData) =>
		{
			if (callback != null)
			{
				callback(errorCode, rspData);
			}
		}, isMask: false);
	}

	public void ReqTaskNodeTargetWaypoint(int taskId, int nodeId, int waypointId, Action<int, object> callback = null)
	{
		CSTaskNodeTargetWayPointId cSTaskNodeTargetWayPointId = ProtoFactory.Get<CSTaskNodeTargetWayPointId>();
		cSTaskNodeTargetWayPointId.taskId = (uint)taskId;
		cSTaskNodeTargetWayPointId.nodeId = (uint)nodeId;
		cSTaskNodeTargetWayPointId.waypointId = (uint)waypointId;
		NetManager.SendMessage(CSProtoIDType.CSProtoTaskNodeTargetWayPointId, cSTaskNodeTargetWayPointId, (int errorCode, object rspData) =>
		{
			callback?.Invoke(errorCode, rspData);
		}, isMask: false);
	}

	public void ReqTaskFightStart(int taskId, int nodeId, int objId, List<TaskBattleGroup> objIds, int index, OnNetMsgCallback callback = null)
	{
		CSFightInfo cSFightInfo = ProtoFactory.Get<CSFightInfo>();
		for (int i = 0; i < objIds.Count; i++)
		{
			ObjGroupKey objGroupKey = ProtoFactory.Get<ObjGroupKey>();
			objGroupKey.objId = (uint)objIds.get_Item(i).objId;
			objGroupKey.battleGroupId = (uint)objIds.get_Item(i).battleGroupId;
			cSFightInfo.objs.Add(objGroupKey);
		}
		Protocal.Cs.ObjKey objKey = ProtoFactory.Get<Protocal.Cs.ObjKey>();
		objKey.objId = (uint)objId;
		objKey.objIndex = (uint)index;
		cSFightInfo.objKeys.Add(objKey);
		NetManager.SendMessage(CSProtoIDType.CSProtoFightStart, cSFightInfo, (int erroecode, object rspData) =>
		{
			if (callback != null)
			{
				callback?.Invoke(erroecode, rspData);
			}
		});
	}

	public void SetTraceTask(int taskId, OnNetMsgCallback callback = null, bool suppressRealTaskTraceStart = false)
	{
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			string data = LuaShitManager.BattleDataManager.DoFunc<int, string>("getBattleBlockTips", 1023);
			AzurWorld.FlymsgManager.ShowNormalMsg(data);
			return;
		}
		AzurWorld.TaskMgr.GetTaskUIModule()?.PrepareExplicitTraceTaskSelection(taskId, suppressRealTaskTraceStart);
		ReqTaskClientTrace(taskId, isTrace: true, (int errorCode, object _obj) =>
		{
			if (errorCode == 0)
			{
				SyncClientTraceTask(taskId, isTrace: true);
				VarList varList = VarList.Get();
				varList.AddInt(taskId);
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.SetCurrentTracedTask, varList);
				if (callback != null)
				{
					callback(errorCode, _obj);
				}
				VarList varList2 = VarList.Get();
				varList2.AddInt(1);
				varList2.AddBool(value: true);
				EventAdapter<EMainCityEvents>.instance.Dispatch(EMainCityEvents.ChangeTaskHud, varList2);
			}
			else
			{
				AzurWorld.TaskMgr.GetTaskUIModule()?.CancelExplicitTraceTaskSelection(taskId);
			}
		});
	}

	public void DisposeTraceTask(int taskId, Action cb = null, bool forceDispose = false)
	{
		if (LuaShitManager.BattleDataManager.DoFunc<bool>("checkPlayerBattle") && !forceDispose)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(LuaShitManager.BattleDataManager.DoFunc<int, string>("getBattleBlockTips", 1023));
		}
		else
		{
			if (taskId <= 0)
			{
				return;
			}
			AzurWorld.TaskMgr.ReqTaskClientTrace(taskId, isTrace: false, (int _code, object _obj) =>
			{
				if (_code == 0)
				{
					SyncClientTraceTask(taskId, isTrace: false);
					AzurWorld.TaskMgr.Dispatch(ETaskEvent.SetCurrentTracedTask);
					if (cb != null)
					{
						cb();
					}
				}
			});
		}
	}

	private void SyncClientTraceTask(int taskId, bool isTrace)
	{
		if (isTrace)
		{
			if (!traceTaskList.Contains(taskId))
			{
				traceTaskList.Add(taskId);
			}
		}
		else
		{
			traceTaskList.Remove(taskId);
		}
		SortTaskList();
		if (isTrace)
		{
			AzurWorld.TaskMgr.GetTaskUIModule()?.SetCurrentSelectedTaskId(taskId);
		}
		Task task = ((m_executeTaskList.Count > 0) ? m_executeTaskList.get_Item(m_executeTaskList.Count - 1) : null);
		highestPriorityTraceTask = ((task != null && traceTaskList.Contains(task.taskId)) ? task.taskId : 0);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskChangeFirstTraceTask, VarList.Get() < highestPriorityTraceTask);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskChangeTraceTask);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskMainCityUITraceRefresh);
	}

	private OnNetMsgCallback WrapTaskReportCallback(int eventId, int taskId, uint[] requestArgs, OnNetMsgCallback callback)
	{
		return callback;
	}

	private bool TryDeferTaskClientReport(CSProtoIDType protoId, int taskId, int nodeId, Action retry)
	{
		RegisterTaskClientReportRetryEvents();
		bool flag = IsTaskClientReportWaitingForWorld();
		if (!m_taskClientReportRetryListening)
		{
			return false;
		}
		if (!flag)
		{
			return false;
		}
		AddTaskClientReportRetry(protoId, taskId, nodeId, retry);
		return true;
	}

	private bool TrySuspendTaskClientReport(int errorCode, CSProtoIDType protoId, int taskId, int nodeId, Action retry)
	{
		if (errorCode == 0)
		{
			return false;
		}
		RegisterTaskClientReportRetryEvents();
		bool flag = IsTaskClientReportWaitingForWorld();
		if (!m_taskClientReportRetryListening)
		{
			return false;
		}
		if (!flag)
		{
			return false;
		}
		AddTaskClientReportRetry(protoId, taskId, nodeId, retry);
		return true;
	}

	private void AddTaskClientReportRetry(CSProtoIDType protoId, int taskId, int nodeId, Action retry)
	{
		string key = (int)protoId + ":" + taskId + ":" + nodeId;
		m_pendingTaskClientReportRetries.set_Item(key, retry);
	}

	private bool IsTaskClientReportWaitingForWorld()
	{
		if (m_taskClientReportWaitingForWorld || GameFlow.inLoading)
		{
			return true;
		}
		if (AzurWorld.MultiPlayerCityMgr != null)
		{
			return AzurWorld.MultiPlayerCityMgr.IsReqEnterMulityPlayerCity();
		}
		return false;
	}

	internal void RegisterTaskClientReportRetryEvents()
	{
		if (!m_taskClientReportRetryListening && GameFlow.flowEvent != null && EventAdapter<EWorldEvent>.instance != null)
		{
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnTaskClientReportFlowEnd);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneEnd, OnTaskClientReportFlowEnd);
			GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnTaskClientReportFlowEnd);
			EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.MultiPlayerCityReqStateChange, OnMultiPlayerCityReqStateChange);
			m_taskClientReportWaitingForWorld = AzurWorld.MultiPlayerCityMgr != null && AzurWorld.MultiPlayerCityMgr.IsReqEnterMulityPlayerCity();
			m_taskClientReportRetryListening = true;
		}
	}

	private void UnregisterTaskClientReportRetryEvents()
	{
		if (m_taskClientReportRetryListening)
		{
			if (GameFlow.flowEvent != null)
			{
				GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnTaskClientReportFlowEnd);
				GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneEnd, OnTaskClientReportFlowEnd);
				GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.MultiPlayerCityChangeFlowEnd, OnTaskClientReportFlowEnd);
			}
			EventAdapter<EWorldEvent>.instance?.UnregisterEvent(EWorldEvent.MultiPlayerCityReqStateChange, OnMultiPlayerCityReqStateChange);
			m_taskClientReportRetryListening = false;
		}
	}

	private void OnTaskClientReportFlowEnd(EGameFlowEvent eventType, VarList args)
	{
		m_taskClientReportWaitingForWorld = AzurWorld.MultiPlayerCityMgr != null && AzurWorld.MultiPlayerCityMgr.IsReqEnterMulityPlayerCity();
		_ = m_pendingTaskClientReportRetries.Count;
		_ = 0;
		if (!m_taskClientReportWaitingForWorld && !GameFlow.inLoading)
		{
			ExecuteTaskClientReportRetries(eventType.ToString());
		}
	}

	private void OnMultiPlayerCityReqStateChange(EWorldEvent eventType, VarList args)
	{
		if (args != null && args.count > 0)
		{
			m_taskClientReportWaitingForWorld = args.GetBool(0);
			_ = m_pendingTaskClientReportRetries.Count;
			_ = 0;
			if (!m_taskClientReportWaitingForWorld && !GameFlow.inLoading)
			{
				ExecuteTaskClientReportRetries(eventType.ToString());
			}
		}
	}

	private void ExecuteTaskClientReportRetries(string trigger)
	{
		if (m_pendingTaskClientReportRetries.Count != 0)
		{
			List<Action> list = new List<Action>(m_pendingTaskClientReportRetries.Values);
			m_pendingTaskClientReportRetries.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i)?.Invoke();
			}
		}
	}

	private bool CanRetryTaskClientReport(CSProtoIDType protoId, int taskId, int nodeId)
	{
		Task executeTaskById = GetExecuteTaskById(taskId);
		if (executeTaskById == null)
		{
			return false;
		}
		if (executeTaskById.nodes == null || !executeTaskById.nodes.ContainsKey(nodeId))
		{
			return false;
		}
		if (executeTaskById.finishNodes != null && executeTaskById.finishNodes.Contains(nodeId))
		{
			return false;
		}
		return true;
	}

	internal void ClearTaskClientReportRetries()
	{
		_ = m_pendingTaskClientReportRetries.Count;
		_ = 0;
		UnregisterTaskClientReportRetryEvents();
		m_pendingTaskClientReportRetries.Clear();
		m_taskClientReportWaitingForWorld = false;
	}

	public bool IsNewTaskInLatestServerSync(int taskId)
	{
		if (m_latestServerNewTaskIds == null)
		{
			return false;
		}
		for (int i = 0; i < m_latestServerNewTaskIds.Length; i++)
		{
			if (m_latestServerNewTaskIds[i] == taskId)
			{
				return true;
			}
		}
		return false;
	}

	public uint[] GetLatestServerNewTaskIds()
	{
		return m_latestServerNewTaskIds;
	}

	public bool TryGetTracedNewTaskInLatestServerSync(out int taskId)
	{
		taskId = -1;
		if (m_latestServerNewTaskIds == null)
		{
			return false;
		}
		for (int i = 0; i < m_latestServerNewTaskIds.Length; i++)
		{
			int num = (int)m_latestServerNewTaskIds[i];
			if (traceTaskList.Contains(num))
			{
				taskId = num;
				return true;
			}
		}
		return false;
	}

	public bool WasTracedTaskDeletedInLatestServerSync(int taskId)
	{
		return m_latestServerDeletedTracedTaskIds.Contains(taskId);
	}

	public void SetSyncData(SCTaskSync taskSync)
	{
		if (taskSync == null)
		{
			MJLog.LogError("[TaskExec][Sync] 数据解析为空,无法继续执行了!");
			return;
		}
		m_latestServerNewTaskIds = taskSync.newTaskIds;
		if (m_latestServerNewTaskIds != null)
		{
			_ = m_latestServerNewTaskIds.LongLength;
		}
		m_latestServerDeletedTracedTaskIds.Clear();
		m_executeTaskAddedInSync = false;
		bool flag = SyncTaskDelete(taskSync);
		if (taskSync.delTaskRecords != null)
		{
			for (int i = 0; i < taskSync.delTaskRecords.Length; i++)
			{
				m_finishTask.Remove((int)taskSync.delTaskRecords[i]);
			}
		}
		VarList varList = VarList.Get();
		VarList varList2 = VarList.Get();
		if (taskSync.ShouldSerializeNextMainId())
		{
			nextMainTaskId = (int)taskSync.nextMainId;
		}
		bool flag2 = false;
		if (taskSync.tasks != null)
		{
			for (int j = 0; j < taskSync.tasks.Count; j++)
			{
				RefreshTaskDataList(taskSync.tasks.get_Item(j), taskSync.newTaskIds, taskSync.traceLists, out var nonJourneyRefresh);
				flag2 = nonJourneyRefresh;
			}
		}
		if (taskSync.taskRecords != null)
		{
			for (int k = 0; k < taskSync.taskRecords.Count; k++)
			{
				Protocal.Cs.TaskRecord taskRecord = taskSync.taskRecords.get_Item(k);
				if (TDBaseTable<TDTaskTable, TDTask, int>.GetData((int)taskRecord.taskId).type != 9)
				{
					flag2 = true;
				}
				if (!m_finishTask.Contains((int)taskRecord.taskId))
				{
					m_finishTask.Add((int)taskRecord.taskId);
					varList.AddBool(value: true);
					varList2.AddInt((int)taskRecord.taskId);
				}
			}
		}
		if ((taskSync.taskItems != null && taskSync.taskItems.Count > 0) || (taskSync.delTaskItems != null && taskSync.delTaskItems.Length != 0))
		{
			Dictionary<int, int> snapshots = TaskHelper.LoadTaskItemObtainFlymsgSnaps(out var originalData);
			try
			{
				if (taskSync.taskItems != null)
				{
					for (int l = 0; l < taskSync.taskItems.Count; l++)
					{
						SetTaskData(taskSync.taskItems.get_Item(l), taskSync, snapshots);
					}
				}
				if (taskSync.delTaskItems != null)
				{
					for (int m = 0; m < taskSync.delTaskItems.Length; m++)
					{
						DelTaskData((int)taskSync.delTaskItems[m], snapshots);
					}
				}
			}
			finally
			{
				TaskHelper.SaveTaskItemObtainFlymsgSnaps(snapshots, originalData);
			}
		}
		bool traceSetChanged = SyncTraceTask(taskSync.traceLists, taskSync.delTraceLists);
		SortTaskList();
		bool flag3 = SyncHighestTask(taskSync);
		AzurWorld.TaskMgr.BeginTaskSyncHudCoalesce();
		try
		{
			if (flag)
			{
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskServerTaskDeleteSync, VarList.Get() < m_tempToDelTaskList);
			}
			if (flag3)
			{
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskChangeFirstTraceTask, VarList.Get() < highestPriorityTraceTask);
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskChangeTraceTask);
			}
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.CallRefreshTaskMutex);
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskServerDataSync, varList);
			AzurWorld.TaskMgr.SyncWaypointStateFromTaskStore();
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.LateUpdateTaskServerData, varList);
			if (flag2)
			{
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.NoneJourneyTaskRefresh, varList);
			}
			if (flag3 || IsTaskHudSwitchDirty(traceSetChanged, m_executeTaskAddedInSync | flag, taskSync))
			{
				AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskMainCityUITraceRefresh);
			}
		}
		finally
		{
			AzurWorld.TaskMgr.EndTaskSyncHudCoalesce();
		}
	}

	private bool IsTaskHudSwitchDirty(bool traceSetChanged, bool executeSetChanged, SCTaskSync taskSync)
	{
		bool flag = false;
		if (taskSync.ShouldSerializeNextMainId())
		{
			int nextMainId = (int)taskSync.nextMainId;
			flag = nextMainId != m_prevNextMainIdForHud;
			m_prevNextMainIdForHud = nextMainId;
		}
		return traceSetChanged | executeSetChanged | flag;
	}

	private bool SyncTraceTask(uint[] traceLists, uint[] delTraceLists)
	{
		bool result = false;
		if (delTraceLists != null)
		{
			for (int i = 0; i < delTraceLists.Length; i++)
			{
				if (traceTaskList.Contains((int)delTraceLists[i]))
				{
					traceTaskList.Remove((int)delTraceLists[i]);
					result = true;
				}
			}
		}
		if (traceLists != null)
		{
			for (int j = 0; j < traceLists.Length; j++)
			{
				if (!traceTaskList.Contains((int)traceLists[j]))
				{
					traceTaskList.Add((int)traceLists[j]);
					result = true;
				}
			}
		}
		return result;
	}

	private bool SyncHighestTask(SCTaskSync taskSync)
	{
		if (taskSync.traceLists != null || taskSync.delTraceLists != null)
		{
			Task task = ((m_executeTaskList.Count <= 0) ? null : m_executeTaskList.SafeGetData(m_executeTaskList.Count - 1));
			int num = 0;
			if (task != null && traceTaskList.Contains(task.taskId))
			{
				num = task.taskId;
			}
			bool result = num != highestPriorityTraceTask;
			highestPriorityTraceTask = num;
			return result;
		}
		return false;
	}

	private bool SyncTaskDelete(SCTaskSync taskSync)
	{
		if (taskSync.delTasks != null)
		{
			m_tempToDelTaskList.Clear();
			for (int i = 0; i < taskSync.delTasks.Length; i++)
			{
				if (taskSync.delTasks[i] != 0)
				{
					if (traceTaskList.Contains((int)taskSync.delTasks[i]))
					{
						m_latestServerDeletedTracedTaskIds.Add((int)taskSync.delTasks[i]);
					}
					DeleteTaskData((int)taskSync.delTasks[i]);
					m_tempToDelTaskList.Add((int)taskSync.delTasks[i]);
				}
			}
			return m_tempToDelTaskList.Count > 0;
		}
		return false;
	}

	private void SortTaskList()
	{
		if (m_TaskTypeConfigPriorityDic == null)
		{
			m_TaskTypeConfigPriorityDic = new Dictionary<int, int>();
			IReadOnlyList<int> readOnlyList = TDGameExtend.listVal(TDGameTable.GetData("TASK_PRIORITY_ORDER"));
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				m_TaskTypeConfigPriorityDic.set_Item(readOnlyList.get_Item(i), i + 1);
			}
		}
		m_executeTaskList.Sort(m_taskListComparer);
		m_TaskPriorityDic.Clear();
		for (int j = 0; j < m_executeTaskList.Count; j++)
		{
			m_TaskPriorityDic.Add(m_executeTaskList.get_Item(j).taskId, j);
		}
	}

	public List<int> GetRefreshTaskIdList(List<int> result, bool isNeedClear = true)
	{
		if (result == null)
		{
			return null;
		}
		if (isNeedClear)
		{
			result.Clear();
		}
		result.AddRange(m_needRefrshTask);
		m_needRefrshTask.Clear();
		return result;
	}

	public int GetTaskNodeTargetWaypointId(int taskId, int nodeId)
	{
		if (!m_executeTaskDic.TryGetValue(taskId, out var value) || value == null)
		{
			return 0;
		}
		if (value.nodes == null || !value.nodes.TryGetValue(nodeId, out var value2) || value2 == null)
		{
			return 0;
		}
		return value2.TargetWaypointId;
	}

	private void RefreshTaskDataList(Protocal.Cs.Task task, uint[] newTaskIds, uint[] traceLists, out bool nonJourneyRefresh)
	{
		nonJourneyRefresh = false;
		if (task == null)
		{
			return;
		}
		if (Debug.isDebugBuild || Application.isEditor)
		{
			if (!LoginManager.GetOpenInterim())
			{
				TDGame data = TDGameTable.GetData("SKIP_FIRST_TASKID");
				if (TDGameExtend.listVal(data) != null && TDGameExtend.listVal(data).Contains((int)task.taskId))
				{
					return;
				}
			}
		}
		else if (TDGameTable.GetDataByDefaultInt("OPEN_PRELUDE_TASK", 1) != 1)
		{
			TDGame data2 = TDGameTable.GetData("SKIP_FIRST_TASKID");
			if (TDGameExtend.listVal(data2) != null && TDGameExtend.listVal(data2).Contains((int)task.taskId))
			{
				return;
			}
		}
		if (TDBaseTable<TDTaskTable, TDTask, int>.GetData((int)task.taskId).type != 9)
		{
			nonJourneyRefresh = true;
			if (!m_needRefrshTask.Contains((int)task.taskId))
			{
				m_needRefrshTask.Add((int)task.taskId);
			}
		}
		if (m_executeTaskDic.ContainsKey((int)task.taskId))
		{
			Task task2 = m_executeTaskDic.get_Item((int)task.taskId);
			task2.isNew = false;
			task2.RefreshTaskData(task);
			return;
		}
		Task task3 = new Task(task);
		if (newTaskIds != null && newTaskIds.Length != 0)
		{
			if (traceLists != null && traceLists.Length != 0)
			{
				task3.isNew = !traceLists.Contains(task.taskId) && newTaskIds.Contains(task.taskId);
			}
			else
			{
				task3.isNew = newTaskIds.Contains(task.taskId);
			}
		}
		m_executeTaskList.Add(task3);
		m_executeTaskDic.set_Item(task3.taskId, task3);
		m_executeTaskAddedInSync = true;
		if (task3.finalTime > 0)
		{
			m_hasFinalTimeTaskList.Add(task3.taskId);
		}
	}

	private void DeleteTaskData(int taskId)
	{
		if (m_executeTaskDic.TryGetValue(taskId, out var value))
		{
			m_overTask.Add(value);
			m_executeTaskList.Remove(value);
			m_hasFinalTimeTaskList.Remove(value.taskId);
			m_executeTaskDic.Remove(taskId);
			traceTaskList.Remove(taskId);
			RemoveStochasticTask(taskId);
		}
	}

	private void DelTaskData(int itemId, Dictionary<int, int> snapshots)
	{
		for (int i = 0; i < m_taskItemList.Count; i++)
		{
			if (m_taskItemList.get_Item(i).itemId == itemId)
			{
				m_taskItemList.RemoveAt(i);
				TaskHelper.ClearTaskItemObtainFlymsgSnap(itemId, snapshots);
				break;
			}
		}
	}

	private void SetTaskData(Protocal.Cs.TaskItem taskItem, SCTaskSync taskSync, Dictionary<int, int> snapshots)
	{
		int itemId = (int)taskItem.itemId;
		int itemNum = (int)taskItem.itemNum;
		int localTaskItemCount = GetLocalTaskItemCount(itemId);
		int taskItemObtainFlymsgDelta = TaskHelper.GetTaskItemObtainFlymsgDelta(itemId, localTaskItemCount, itemNum, snapshots);
		TaskItem taskItem2 = new TaskItem
		{
			itemId = itemId,
			itemNum = itemNum
		};
		for (int i = 0; i < m_taskItemList.Count; i++)
		{
			if (m_taskItemList.get_Item(i).itemId == itemId)
			{
				m_taskItemList.set_Item(i, taskItem2);
				TaskHelper.TryEnqueueTaskItemObtainFlymsg(itemId, taskItemObtainFlymsgDelta, taskSync);
				TaskHelper.UpdateTaskItemObtainFlymsgSnapAfterSync(itemId, itemNum, snapshots);
				return;
			}
		}
		m_taskItemList.Add(taskItem2);
		TaskHelper.TryEnqueueTaskItemObtainFlymsg(itemId, taskItemObtainFlymsgDelta, taskSync);
		TaskHelper.UpdateTaskItemObtainFlymsgSnapAfterSync(itemId, itemNum, snapshots);
	}

	private int GetLocalTaskItemCount(int itemId)
	{
		for (int i = 0; i < m_taskItemList.Count; i++)
		{
			if (m_taskItemList.get_Item(i).itemId == itemId)
			{
				return m_taskItemList.get_Item(i).itemNum;
			}
		}
		return 0;
	}

	public bool IsStochasticTaskValid(int taskId)
	{
		foreach (StochasticTaskAreaInfo value in m_stochasticTaskAreas.Values)
		{
			if (value.taskIds.Contains(taskId))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetStochasticTaskStartTime(int taskId, out int startTimeStamp)
	{
		foreach (StochasticTaskAreaInfo value in m_stochasticTaskAreas.Values)
		{
			if (value.taskIds.Contains(taskId))
			{
				startTimeStamp = value.timeStamp;
				return true;
			}
		}
		startTimeStamp = -1;
		return false;
	}

	public bool IsStochasticTaskAreaTrigged(int areaId)
	{
		return m_stochasticTaskAreas.ContainsKey(areaId);
	}

	public void SetStochasticTaskSyncData(SCTaskRandomAreaSync syncInfo)
	{
		if (syncInfo == null || syncInfo.areasIds == null)
		{
			return;
		}
		uint[] areasIds = syncInfo.areasIds;
		foreach (uint num in areasIds)
		{
			m_stochasticTaskAreas.set_Item((int)num, new StochasticTaskAreaInfo
			{
				areaId = (int)num,
				timeStamp = (int)syncInfo.time
			});
		}
		if (syncInfo.taskIds == null)
		{
			return;
		}
		areasIds = syncInfo.taskIds;
		foreach (uint num2 in areasIds)
		{
			int taskGroupId = TDTaskRandomgroupTable.GetTaskGroupId((int)num2);
			if (m_stochasticTaskAreas.TryGetValue(taskGroupId, out var value))
			{
				value.taskIds.Add((int)num2);
			}
		}
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.StochasticTaskRefresh);
	}

	public Dictionary<int, StochasticTaskAreaInfo> GetTodayStochasticTaskData()
	{
		return m_stochasticTaskAreas;
	}

	private void RemoveStochasticTask(int TaskId)
	{
		foreach (StochasticTaskAreaInfo value in m_stochasticTaskAreas.Values)
		{
			if (value.taskIds.Contains(TaskId))
			{
				value.taskIds.Remove(TaskId);
			}
		}
	}

	public long GetTaskFinalTime(int taskId)
	{
		if (m_executeTaskDic.TryGetValue(taskId, out var value))
		{
			return value.finalTime;
		}
		return 0L;
	}

	public void DeleteTaskIsFinal(List<int> result)
	{
		if (result == null || result.Count <= 0)
		{
			return;
		}
		m_delTaskIds.Clear();
		foreach (int item in result)
		{
			DeleteTaskData(item);
		}
		m_delTaskIds.AddRange(result);
		VarList varList = VarList.Get();
		varList.AddObject(m_delTaskIds);
		AzurWorld.TaskMgr.RebuildStartNpcIdList(m_delTaskIds);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.LateUpdateTaskServerData, VarList.Get());
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskServerTaskDeleteSync, varList);
	}

	public void DayEndClearStochasticTask()
	{
		List<int> list = new List<int>();
		foreach (StochasticTaskAreaInfo value in m_stochasticTaskAreas.Values)
		{
			list.AddRange(value.taskIds);
		}
		m_stochasticTaskAreas.Clear();
		VarList varList = VarList.Get();
		m_delTaskIds.Clear();
		foreach (int item in list)
		{
			DeleteTaskData(item);
			m_delTaskIds.Add(item);
		}
		varList.AddObject(m_delTaskIds);
		AzurWorld.TaskMgr.RebuildStartNpcIdList(m_delTaskIds);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.LateUpdateTaskServerData, VarList.Get());
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskServerTaskDeleteSync, varList);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.StochasticTaskClear);
	}
}
