using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public class TaskBeforConditionGroup
{
	private TaskBeforSystemData m_taskBeforData;

	private TaskStore m_taskStore;

	private Dictionary<int, List<BeforBaseData>> m_baseDataDic = new Dictionary<int, List<BeforBaseData>>();

	private Dictionary<int, TaskBeforConditionNode> m_beforNodeDic = new Dictionary<int, TaskBeforConditionNode>();

	private List<int> m_notStartTaskList = new List<int>();

	private List<int> m_finishTaskIdList = new List<int>();

	private List<int> m_executeTaskIdList = new List<int>();

	private List<int> m_canAttachIdList = new List<int>();

	private List<int> m_removeBeforTaskIdList = new List<int>();

	private TaskStore taskStore
	{
		get
		{
			if (m_taskStore == null)
			{
				m_taskStore = StoreManager.GetStore<TaskStore>();
			}
			return m_taskStore;
		}
	}

	public TaskCore taskCore { get; set; }

	public bool CheckTaskBeforDataIsOpen(int taskId, TaskLockInfo taskLockInfo)
	{
		return CheckTaskUnlockCondition(taskId, taskLockInfo);
	}

	private bool CheckTaskUnlockCondition(int taskId, TaskLockInfo taskLockInfo = null)
	{
		if (!TDTaskTable.IsHasTask(taskId))
		{
			return false;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (!TaskHelper.IsTaskValidInCurrentReviewMode(data.isReviewMode_tishen))
		{
			if (taskLockInfo != null)
			{
				taskLockInfo.pass = false;
			}
			return false;
		}
		List<List<int>> listListInt = Singleton<TableMgr>.Instance.GetListListInt(data.unlockconditionVStr);
		bool flag = AzurWorld.ConditionMgr.CheckCond(listListInt);
		if (taskLockInfo != null)
		{
			taskLockInfo.pass = flag;
			if (listListInt == null)
			{
				return flag;
			}
			for (int i = 0; i < listListInt.Count; i++)
			{
				List<int> list = listListInt.get_Item(i);
				if (list != null && list.Count >= 2)
				{
					int num = list.get_Item(0);
					if (num == 2004 || num == 2007)
					{
						taskLockInfo.param.Add(num);
						taskLockInfo.param.Add(list.get_Item(1));
					}
				}
			}
		}
		return flag;
	}

	public void SetTaskBeforSystemData(TaskBeforSystemData beforeMetaData)
	{
		m_taskBeforData = beforeMetaData;
		taskStore.GetFinishTaskIdList(m_finishTaskIdList);
		taskStore.GetExecuteTaskIdList(m_executeTaskIdList);
		for (int i = 0; i < m_taskBeforData.conditionDic.Count; i++)
		{
			BeforBaseData beforBaseData = m_taskBeforData.conditionDic.get_Item(i);
			if (beforBaseData.taskId != 0 && !m_finishTaskIdList.Contains(beforBaseData.taskId) && !m_executeTaskIdList.Contains(beforBaseData.taskId) && TDTaskTable.IsHasTask(beforBaseData.taskId))
			{
				if (!m_notStartTaskList.Contains(beforBaseData.taskId))
				{
					m_notStartTaskList.Add(beforBaseData.taskId);
				}
				if (!m_baseDataDic.ContainsKey(beforBaseData.taskId))
				{
					m_baseDataDic.set_Item(beforBaseData.taskId, new List<BeforBaseData>());
				}
				if (!m_baseDataDic.get_Item(beforBaseData.taskId).Contains(beforBaseData))
				{
					m_baseDataDic.get_Item(beforBaseData.taskId).Add(beforBaseData);
				}
			}
		}
	}

	public void GetCanAttachTaskIdList(List<int> result)
	{
		for (int i = 0; i < m_notStartTaskList.Count; i++)
		{
			int num = m_notStartTaskList.get_Item(i);
			if (TDTaskTable.IsHasTask(num) && !m_taskStore.IsExecuteTask(num) && !m_taskStore.IsFinishTask(num) && CheckIsCanStochasticTask(num) && m_baseDataDic.ContainsKey(num) && CheckTaskBeforDataIsOpen(num, null))
			{
				result.Add(num);
			}
		}
	}

	public void RemoveBeforTaskNode(List<int> result)
	{
		if (result == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < result.Count; i++)
		{
			int num = result.get_Item(i);
			if (m_beforNodeDic.ContainsKey(num) && RemoveBeforTaskNode(num))
			{
				flag = true;
			}
		}
	}

	public void CreatBeforNodeData()
	{
		if (AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			return;
		}
		m_canAttachIdList.Clear();
		taskStore.GetFinishTaskIdList(m_finishTaskIdList);
		taskStore.GetExecuteTaskIdList(m_executeTaskIdList);
		GetCanAttachTaskIdList(m_canAttachIdList);
		bool isRefresh = RemoveInvalidBeforTaskNode();
		if (TryGetCurrentDungeonTaskInCanAttachList(m_canAttachIdList, out var dungeonTaskId))
		{
			if (DungeonTaskRuntime.TryDelayCurrentTaskUntilSceneReady(dungeonTaskId, CreatBeforNodeData, null))
			{
				DispatchBeforTaskRefresh(isRefresh);
				return;
			}
			if (m_beforNodeDic.ContainsKey(dungeonTaskId))
			{
				TaskBeforConditionNode taskBeforConditionNode = m_beforNodeDic.get_Item(dungeonTaskId);
				if (!taskBeforConditionNode.IsTaskAcceptDisabled())
				{
					taskBeforConditionNode.NodeRefresh();
					DispatchBeforTaskRefresh(isRefresh);
					return;
				}
				if (!RemoveBeforTaskNode(dungeonTaskId))
				{
					DispatchBeforTaskRefresh(isRefresh);
					return;
				}
				isRefresh = true;
			}
			if (m_baseDataDic.TryGetValue(dungeonTaskId, out var value) && CheckHasNPCTalkAttach(value))
			{
				TaskBeforConditionNode taskBeforConditionNode2 = ClassManager.Get<TaskBeforConditionNode>();
				m_beforNodeDic.set_Item(dungeonTaskId, taskBeforConditionNode2);
				taskBeforConditionNode2.TaskCoreSet(taskCore);
				taskBeforConditionNode2.NodeInit(dungeonTaskId, null);
				taskBeforConditionNode2.SetBaseNodeDataList(value);
				isRefresh = true;
				DispatchBeforTaskRefresh(isRefresh);
				return;
			}
		}
		for (int i = 0; i < m_canAttachIdList.Count; i++)
		{
			int num = m_canAttachIdList.get_Item(i);
			if (m_beforNodeDic.ContainsKey(num))
			{
				TaskBeforConditionNode taskBeforConditionNode3 = m_beforNodeDic.get_Item(num);
				if (!taskBeforConditionNode3.IsTaskAcceptDisabled())
				{
					taskBeforConditionNode3.NodeRefresh();
					continue;
				}
				if (!RemoveBeforTaskNode(num))
				{
					continue;
				}
				isRefresh = true;
			}
			if (m_baseDataDic.TryGetValue(num, out var value2) && CheckHasNPCTalkAttach(value2))
			{
				isRefresh = true;
				TaskBeforConditionNode taskBeforConditionNode4 = ClassManager.Get<TaskBeforConditionNode>();
				m_beforNodeDic.set_Item(num, taskBeforConditionNode4);
				taskBeforConditionNode4.TaskCoreSet(taskCore);
				taskBeforConditionNode4.NodeInit(num, null);
				taskBeforConditionNode4.SetBaseNodeDataList(value2);
			}
		}
		DispatchBeforTaskRefresh(isRefresh);
	}

	private bool RemoveInvalidBeforTaskNode()
	{
		m_removeBeforTaskIdList.Clear();
		foreach (KeyValuePair<int, TaskBeforConditionNode> item in m_beforNodeDic)
		{
			if (!m_canAttachIdList.Contains(item.Key))
			{
				m_removeBeforTaskIdList.Add(item.Key);
			}
		}
		bool result = false;
		for (int i = 0; i < m_removeBeforTaskIdList.Count; i++)
		{
			if (RemoveBeforTaskNode(m_removeBeforTaskIdList.get_Item(i)))
			{
				result = true;
			}
		}
		return result;
	}

	private bool RemoveBeforTaskNode(int taskId)
	{
		if (!m_beforNodeDic.TryGetValue(taskId, out var value))
		{
			return false;
		}
		value.DisableTaskAccept();
		if (value.HasActiveAcceptFlow())
		{
			return false;
		}
		value.NodeDelete();
		m_beforNodeDic.Remove(taskId);
		ClassManager.Free(value);
		return true;
	}

	private void DispatchBeforTaskRefresh(bool isRefresh)
	{
		if (isRefresh)
		{
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskBeforStartDataRefresh);
		}
	}

	private bool TryGetCurrentDungeonTaskInCanAttachList(List<int> taskIds, out int dungeonTaskId)
	{
		dungeonTaskId = 0;
		if (taskIds == null || AzurWorld.DungeonMgr == null)
		{
			return false;
		}
		if (!AzurWorld.DungeonMgr.CheckIsDungeonScene() || !AzurWorld.DungeonMgr.IsInDungeonTaskInstance())
		{
			return false;
		}
		int currentDungeonTaskId = AzurWorld.DungeonMgr.GetCurrentDungeonTaskId();
		if (currentDungeonTaskId <= 0 || !taskIds.Contains(currentDungeonTaskId))
		{
			return false;
		}
		dungeonTaskId = currentDungeonTaskId;
		return true;
	}

	public void OnReset()
	{
		ClearRuntimeForFullReconnect();
		m_baseDataDic.Clear();
		m_taskBeforData = null;
		m_notStartTaskList.Clear();
	}

	internal void ClearRuntimeForFullReconnect()
	{
		foreach (KeyValuePair<int, TaskBeforConditionNode> item in m_beforNodeDic)
		{
			ClassManager.Free(item.Value);
		}
		m_beforNodeDic.Clear();
		m_executeTaskIdList.Clear();
		m_finishTaskIdList.Clear();
		m_canAttachIdList.Clear();
		m_removeBeforTaskIdList.Clear();
	}

	private bool CheckHasNPCTalkAttach(List<BeforBaseData> result)
	{
		if (result == null)
		{
			return false;
		}
		bool result2 = false;
		for (int i = 0; i < result.Count; i++)
		{
			BeforBaseData beforBaseData = result.get_Item(i);
			if (beforBaseData == null || beforBaseData.conditions == null || beforBaseData.conditions.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < beforBaseData.conditions.Count; j++)
			{
				if (beforBaseData.conditions.get_Item(j).contentType == 15200)
				{
					result2 = true;
				}
			}
		}
		return result2;
	}

	private bool CheckIsCanStochasticTask(int taskId)
	{
		if (TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).type == 7)
		{
			if (m_taskStore.IsFinishTask(taskId))
			{
				return false;
			}
			return m_taskStore.IsStochasticTaskValid(taskId);
		}
		return true;
	}
}
