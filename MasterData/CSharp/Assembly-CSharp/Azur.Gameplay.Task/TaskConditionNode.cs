using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskConditionNode : TaskNodeBase
{
	protected int nowIndex = -1;

	protected int maxEntities = -1;

	protected bool toOverAction;

	protected bool beforActionOver;

	protected List<TaskEntityBase> beforeEntities = new List<TaskEntityBase>();

	protected List<TaskEntityBase> conditionEntities = new List<TaskEntityBase>();

	protected List<TaskEntityBase> afterEntities = new List<TaskEntityBase>();

	protected Dictionary<int, List<TaskEntityBase>> conditionAfterEntities = new Dictionary<int, List<TaskEntityBase>>();

	private Queue<TaskEntityBase> exeEntitesQueue = new Queue<TaskEntityBase>();

	private ITaskStoryRangeEntryValidator m_NodeStoryRangeEntryValidator;

	private List<int> m_needOverIndex = new List<int>();

	private TaskEntityBase m_exeEntity;

	private ETaskTryExecuteType m_ExecuteType = ETaskTryExecuteType.TaskNodeNone;

	private int m_nodeGeneration;

	private int m_phaseRequestVersion;

	public TaskConditionNodeData nodeData => GetNodeData<TaskConditionNodeData>();

	public override void RefreshCurrentAction()
	{
		RefreshAction(m_exeEntity);
	}

	public override TaskEntityBase GetCurrentAction()
	{
		return m_exeEntity;
	}

	public override void NodeCreat()
	{
		base.NodeCreat();
	}

	public override void NodeInit(int taskId, TaskBaseNodeData nodeData)
	{
		base.NodeInit(taskId, nodeData);
		m_nodeGeneration++;
		m_NodeStoryRangeEntryValidator = null;
		if (beforeEntities.Count <= 0 && afterEntities.Count <= 0 && conditionEntities.Count <= 0)
		{
			SetTaskEntityContent(this.nodeData.beforActionList, beforeEntities, taskId, nodeData.id, OnEntityExecuteBeforActionOver);
			SetTaskEntityContent(this.nodeData.afterActionList, afterEntities, taskId, nodeData.id, OnEntityExecuteAfterActionOver);
			SetTaskEntityContent(this.nodeData.conditionList, conditionEntities, taskId, nodeData.id, OnEntityExecuteConditionOver);
			int num = 0;
			while (this.nodeData.taskCondAfterActionList != null && num < this.nodeData.taskCondAfterActionList.Count)
			{
				TaskCondAfterActionData taskCondAfterActionData = this.nodeData.taskCondAfterActionList.get_Item(num);
				List<TaskEntityBase> list = new List<TaskEntityBase>();
				conditionAfterEntities.set_Item(taskCondAfterActionData.coditionIndex, list);
				SetTaskEntityContent(taskCondAfterActionData.conditionAfterAction, list, taskId, nodeData.id, OnEntityConditionActionOver);
				num++;
			}
			nowIndex = 0;
			maxEntities = beforeEntities.Count + afterEntities.Count + conditionEntities.Count;
		}
	}

	private bool TryGetConditionMapData(TaskConditionBaseData condition, out TaskMapTriggerData mapData)
	{
		mapData = null;
		if (condition == null)
		{
			return false;
		}
		if (condition is TaskCondAreaTriggerData { hideTraceInfo: not false })
		{
			return false;
		}
		if (condition.mapData != null)
		{
			mapData = condition.mapData;
			return true;
		}
		if (condition is TaskCondAreaTriggerData areaTriggerData)
		{
			mapData = CreateAreaTriggerMapData(areaTriggerData);
			return mapData != null;
		}
		return false;
	}

	private TaskMapTriggerData CreateAreaTriggerMapData(TaskCondAreaTriggerData areaTriggerData)
	{
		if (areaTriggerData == null || areaTriggerData.configId <= 0)
		{
			return null;
		}
		TDWorldAreaUnitDefine data = TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(areaTriggerData.configId);
		if (data == null)
		{
			return null;
		}
		List<float> areaPos = data.GetAreaPos();
		Vector3Data vector3Data = new Vector3Data();
		if (areaPos != null && areaPos.Count >= 3)
		{
			vector3Data.x = areaPos.get_Item(0);
			vector3Data.y = areaPos.get_Item(1);
			vector3Data.z = areaPos.get_Item(2);
			AlignAreaTraceTargetToGround(data, vector3Data);
		}
		return new TaskMapTriggerData
		{
			sceneId = data.GetSceneId(),
			triggerType = 1,
			targetId = 0L,
			targetPos = vector3Data,
			isNeedMerge = false,
			mergeId = 0,
			isClientCreate = true
		};
	}

	private void AlignAreaTraceTargetToGround(TDWorldAreaUnitDefine areaCfg, Vector3Data targetPos)
	{
		if (!(areaCfg == null) && targetPos != null)
		{
			float height = areaCfg.GetHeight();
			Vector3 sourcePos = new Vector3(targetPos.x, height, targetPos.z);
			int calCount = Mathf.Max(1, Mathf.CeilToInt(height * 20f));
			if (NavMeshManager.VerticalSamplePosition(sourcePos, out var hitPosition, -1, calCount, 0.05f))
			{
				targetPos.y = hitPosition.y;
			}
		}
	}

	public override void GetNodeProgress(List<TaskInfoData> result)
	{
		if (result == null)
		{
			return;
		}
		base.GetNodeProgress(result);
		int num = -1;
		for (int i = 0; i < conditionEntities.Count; i++)
		{
			TaskEntityBase taskEntityBase = conditionEntities.SafeGetData(i);
			TaskInfoData progress = taskEntityBase.GetProgress();
			if (progress.hideOptional)
			{
				continue;
			}
			if (progress.mergeTarget)
			{
				if (num < 0)
				{
					progress.mergedCompleteIndex = new List<bool>();
					progress.mergedMapDatas = new List<TaskMapTriggerData>();
					result.Add(progress);
					num = result.Count - 1;
				}
				int index = num;
				TaskInfoData value = result.get_Item(index);
				value.mergeTargetFinish += (progress.isComplate ? 1 : 0);
				value.mergeTargetCount++;
				value.isComplate &= progress.isComplate;
				TaskConditionBaseData contentData = taskEntityBase.GetContentData<TaskConditionBaseData>();
				if (contentData != null && contentData.useMultiData && contentData.mapDatas != null && contentData.mapDatas.Count > 0)
				{
					for (int j = 0; j < contentData.mapDatas.Count; j++)
					{
						value.mergedMapDatas.Add(contentData.mapDatas.get_Item(j));
						value.mergedCompleteIndex.Add(progress.isComplate);
					}
				}
				else
				{
					value.mergedMapDatas.Add(TryGetConditionMapData(contentData, out var mapData) ? mapData : null);
					value.mergedCompleteIndex.Add(progress.isComplate);
				}
				result.set_Item(index, value);
			}
			else
			{
				result.Add(progress);
			}
		}
	}

	public override void NodeDelete()
	{
		m_nodeGeneration++;
		m_phaseRequestVersion++;
		base.NodeDelete();
	}

	public override void NodeExecute()
	{
		base.NodeExecute();
		if (CheckNodeBeforActionOver())
		{
			OnEntityExecuteConditionOver(isOver: true);
			return;
		}
		if (beforeEntities.Count > 0)
		{
			for (int i = 0; i < beforeEntities.Count; i++)
			{
				exeEntitesQueue.Enqueue(beforeEntities.get_Item(i));
			}
		}
		ToExecuteTaskEntity(ETaskTryExecuteType.TaskNodeBefor);
	}

	public override void NodeRefresh()
	{
		base.NodeRefresh();
		canNextNode = false;
		if (m_exeEntity == null && (m_ExecuteType != ETaskTryExecuteType.TaskNodeBefor || CheckNodeBeforActionOver()))
		{
			ContinueNodeEntityExecution();
		}
	}

	public void ContinueNodeEntityExecution()
	{
		bool flag = true;
		bool flag2 = false;
		StoreManager.GetStore<TaskStore>();
		for (int i = 0; i < conditionEntities.Count; i++)
		{
			if (!conditionEntities.get_Item(i).IsComplate())
			{
				if (!conditionEntities.get_Item(i).IsUnneedCompleted())
				{
					flag = false;
				}
				conditionEntities.get_Item(i).Refresh();
			}
			else if (conditionEntities.get_Item(i).IsUnneedCompleted())
			{
				if (conditionEntities.get_Item(i).IsComplate())
				{
					conditionEntities.get_Item(i).Complate();
					if (InsetCondAfterAction(i))
					{
						flag2 = true;
						flag = false;
					}
				}
			}
			else
			{
				conditionEntities.get_Item(i).Complate();
				if (InsetCondAfterAction(i))
				{
					flag2 = true;
					flag = false;
				}
			}
		}
		if (flag)
		{
			TryExecuteNodeAfterAction();
		}
		else if (flag2)
		{
			ToExecuteTaskEntity(ETaskTryExecuteType.TaskNodeConditionAction);
		}
		else
		{
			ToExecuteTaskEntity(ETaskTryExecuteType.TaskNodeCondition);
		}
	}

	public override void NodeCheck()
	{
		base.NodeCheck();
		if (m_ExecuteType == ETaskTryExecuteType.TaskNodeNone || exeEntitesQueue.Count > 0 || m_exeEntity != null)
		{
			return;
		}
		if (m_ExecuteType == ETaskTryExecuteType.TaskNodeBefor)
		{
			Lens.Gameplay.UI.Task task = StoreManager.GetStore<TaskStore>()?.GetExecuteTaskById(taskId);
			TaskNode value = null;
			if (task != null && task.nodes != null)
			{
				task.nodes.TryGetValue(nodeId, out value);
			}
			if (value != null && value.clientBefore)
			{
				OnExecuteBeforOver();
				return;
			}
		}
		ToExecuteTaskEntity(m_ExecuteType);
	}

	public override void OnReset()
	{
		base.OnReset();
		for (int i = 0; i < beforeEntities.Count; i++)
		{
			TaskEntityBase taskEntityBase = beforeEntities.get_Item(i);
			taskEntityBase.Delete();
			ClassManager.Free(taskEntityBase);
		}
		for (int j = 0; j < afterEntities.Count; j++)
		{
			TaskEntityBase taskEntityBase2 = afterEntities.get_Item(j);
			taskEntityBase2.Delete();
			ClassManager.Free(taskEntityBase2);
		}
		for (int k = 0; k < conditionEntities.Count; k++)
		{
			TaskEntityBase taskEntityBase3 = conditionEntities.get_Item(k);
			taskEntityBase3.Delete();
			ClassManager.Free(taskEntityBase3);
		}
		beforeEntities.Clear();
		conditionEntities.Clear();
		afterEntities.Clear();
		exeEntitesQueue.Clear();
		foreach (KeyValuePair<int, List<TaskEntityBase>> conditionAfterEntity in conditionAfterEntities)
		{
			for (int l = 0; l < conditionAfterEntity.Value.Count; l++)
			{
				TaskEntityBase taskEntityBase4 = conditionAfterEntity.Value.get_Item(l);
				taskEntityBase4.Delete();
				ClassManager.Free(taskEntityBase4);
			}
		}
		conditionAfterEntities.Clear();
		m_needOverIndex.Clear();
		toOverAction = false;
		beforActionOver = false;
		nowIndex = -1;
		maxEntities = -1;
		m_exeEntity = null;
		m_NodeStoryRangeEntryValidator = null;
		m_ExecuteType = ETaskTryExecuteType.TaskNodeNone;
	}

	public override void GetCommmonData(List<TaskMapTriggerData> triggerData, int index = 0, bool isMerge = true, bool isClear = false)
	{
		if (triggerData == null)
		{
			return;
		}
		if (isClear)
		{
			triggerData.Clear();
		}
		if (isMerge)
		{
			for (int i = 0; i < conditionEntities.Count; i++)
			{
				TaskEntityBase taskEntityBase = conditionEntities.get_Item(i);
				if (taskEntityBase == null || taskEntityBase.IsComplate())
				{
					continue;
				}
				TaskConditionBaseData contentData = taskEntityBase.GetContentData<TaskConditionBaseData>();
				bool flag = true;
				if (contentData.useMultiData)
				{
					if (contentData.mapDatas == null)
					{
						continue;
					}
					foreach (TaskMapTriggerData mapData3 in contentData.mapDatas)
					{
						if (!mapData3.isNeedMerge)
						{
							triggerData.Add(mapData3);
							continue;
						}
						for (int j = 0; j < triggerData.Count; j++)
						{
							if (triggerData.get_Item(j).isNeedMerge && triggerData.get_Item(j).mergeId == mapData3.mergeId && mapData3.mergeId != 0)
							{
								flag = false;
								break;
							}
						}
						if (flag)
						{
							triggerData.Add(mapData3);
						}
					}
				}
				else
				{
					if (!TryGetConditionMapData(contentData, out var mapData))
					{
						continue;
					}
					if (!mapData.isNeedMerge)
					{
						triggerData.Add(mapData);
						continue;
					}
					for (int k = 0; k < triggerData.Count; k++)
					{
						if (triggerData.get_Item(k).isNeedMerge && triggerData.get_Item(k).mergeId == mapData.mergeId && mapData.mergeId != 0)
						{
							flag = false;
							break;
						}
					}
					if (flag)
					{
						triggerData.Add(mapData);
					}
				}
			}
			return;
		}
		for (int l = 0; l < conditionEntities.Count; l++)
		{
			TaskEntityBase taskEntityBase2 = conditionEntities.get_Item(l);
			if (taskEntityBase2 == null)
			{
				continue;
			}
			TaskConditionBaseData contentData2 = taskEntityBase2.GetContentData<TaskConditionBaseData>();
			if (contentData2.index != index)
			{
				continue;
			}
			if (contentData2.useMultiData)
			{
				if (contentData2.mapDatas == null)
				{
					continue;
				}
				{
					foreach (TaskMapTriggerData mapData4 in contentData2.mapDatas)
					{
						triggerData.Add(mapData4);
					}
					break;
				}
			}
			if (TryGetConditionMapData(contentData2, out var mapData2))
			{
				triggerData.Add(mapData2);
			}
			break;
		}
	}

	protected void ToExecuteTaskEntity(ETaskTryExecuteType taskNodeAfter)
	{
		m_ExecuteType = taskNodeAfter;
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (exeEntitesQueue.Count <= 0)
		{
			TaskStore store = StoreManager.GetStore<TaskStore>();
			TaskMsgServiceHandler baseHandle = m_taskCore.GetBaseHandle<TaskMsgServiceHandler>();
			m_exeEntity = null;
			switch (taskNodeAfter)
			{
			case ETaskTryExecuteType.TaskNodeBefor:
				if (data.type == 9)
				{
					int num5 = taskId;
					int num6 = nodeId;
					OnExecuteBeforOver();
					baseHandle.ReqTaskClientBeforeSave(num5, num6);
				}
				else
				{
					store.ReqTaskClientBeforeSave(taskId, nodeId, GuardPhaseCallback(taskNodeAfter, OnExecuteBeforOver));
				}
				return;
			case ETaskTryExecuteType.TaskNodeAfter:
			{
				int num3 = taskId;
				int num4 = nodeId;
				if (data.type == 9)
				{
					OnExecuteNetAllOver();
					AfterCreateActQueue();
					baseHandle.ReqTaskClientAfterSave(num3, num4);
				}
				else
				{
					OnNetMsgCallback callback = GuardPhaseCallback(taskNodeAfter, OnExecuteNetAllOver);
					AfterCreateActQueue();
					store.ReqTaskClientAfterSave(num3, num4, callback);
				}
				return;
			}
			case ETaskTryExecuteType.TaskNodeConditionAction:
				if (data.type == 9)
				{
					int num = taskId;
					int num2 = nodeId;
					List<int> indexs = new List<int>(m_needOverIndex);
					OnExecuteNetOver();
					baseHandle.ReqTaskClientCondAfterSave(num, num2, indexs);
				}
				else
				{
					store.ReqTaskClientCondAfterSave(taskId, nodeId, m_needOverIndex, GuardPhaseCallback(taskNodeAfter, OnExecuteNetOver));
				}
				return;
			case ETaskTryExecuteType.TaskNodeCondition:
				SendTaskNodeOver();
				m_ExecuteType = ETaskTryExecuteType.TaskNodeNone;
				return;
			}
		}
		TaskEntityBase taskEntityBase = exeEntitesQueue.Dequeue();
		if (!taskEntityBase.GetState())
		{
			if (taskEntityBase.IsComplate())
			{
				ToExecuteTaskEntity(taskNodeAfter);
				return;
			}
			m_exeEntity = taskEntityBase;
			taskEntityBase.Execute();
		}
	}

	private void OnExecuteBeforOver(int errorcode = 0, object msgdata = null)
	{
		if (errorcode == 0)
		{
			m_ExecuteType = ETaskTryExecuteType.TaskNodeNone;
			OnEntityExecuteConditionOver(isOver: true);
		}
	}

	private void OnExecuteNetOver(int errorcode = 0, object msgdata = null)
	{
		if (errorcode == 0 && nodeData != null)
		{
			m_needOverIndex.Clear();
			m_ExecuteType = ETaskTryExecuteType.TaskNodeNone;
			ContinueNodeEntityExecution();
		}
	}

	private void OnExecuteNetAllOver(int errorcode = 0, object msgdata = null)
	{
		if (errorcode == 0 && nodeData != null)
		{
			SendTaskNodeAllOver();
			m_ExecuteType = ETaskTryExecuteType.TaskNodeNone;
		}
	}

	private void OnEntityExecuteBeforActionOver(bool isOver)
	{
		if (isOver)
		{
			ToExecuteTaskEntity(ETaskTryExecuteType.TaskNodeBefor);
		}
	}

	private void OnEntityExecuteAfterActionOver(bool isOver)
	{
		if (isOver)
		{
			ToExecuteTaskEntity(ETaskTryExecuteType.TaskNodeAfter);
		}
	}

	private void OnEntityConditionActionOver(bool isOver)
	{
		if (isOver)
		{
			ToExecuteTaskEntity(ETaskTryExecuteType.TaskNodeConditionAction);
		}
	}

	protected bool CheckNodeBeforActionOver()
	{
		TaskStore store = StoreManager.GetStore<TaskStore>();
		beforActionOver = store.GetTaskNodeBeforIsFinish(taskId, nodeId);
		return beforActionOver;
	}

	private void OnEntityExecuteConditionOver(bool isOver)
	{
		int num = 0;
		bool flag = false;
		bool flag2 = true;
		for (int i = 0; i < conditionEntities.Count; i++)
		{
			if (conditionEntities.get_Item(i).IsUnneedCompleted() && !conditionEntities.get_Item(i).IsComplate() && !conditionEntities.get_Item(i).IsStepOver())
			{
				conditionEntities.get_Item(i).Execute();
			}
			if (conditionEntities.get_Item(i).IsStepOver() || conditionEntities.get_Item(i).IsComplate() || conditionEntities.get_Item(i).IsUnneedCompleted())
			{
				num++;
				continue;
			}
			debugIndex = num;
			conditionEntities.get_Item(i).Execute();
			return;
		}
		for (int j = 0; j < conditionEntities.Count; j++)
		{
			if (conditionEntities.get_Item(j).IsComplate())
			{
				if (InsetCondAfterAction(j))
				{
					flag = true;
				}
			}
			else if (!conditionEntities.get_Item(j).IsUnneedCompleted())
			{
				flag2 = false;
			}
		}
		if (flag)
		{
			ToExecuteTaskEntity(ETaskTryExecuteType.TaskNodeConditionAction);
		}
		else if (flag2)
		{
			TryExecuteNodeAfterAction();
		}
		else if (num == conditionEntities.Count)
		{
			ToExecuteTaskEntity(ETaskTryExecuteType.TaskNodeCondition);
		}
	}

	private bool InsetCondAfterAction(int index)
	{
		if (!StoreManager.GetStore<TaskStore>().IsEntityComplate(taskId, nodeId, index))
		{
			ITaskStoryRangeEntryValidator taskStoryRangeEntryValidator = conditionEntities.get_Item(index) as ITaskStoryRangeEntryValidator;
			if (taskStoryRangeEntryValidator != null && !taskStoryRangeEntryValidator.IsAutomaticRangeTrigger)
			{
				taskStoryRangeEntryValidator = null;
			}
			m_NodeStoryRangeEntryValidator = taskStoryRangeEntryValidator;
			if (!m_needOverIndex.Contains(index))
			{
				m_needOverIndex.Add(index);
			}
			if (!conditionAfterEntities.ContainsKey(index) || conditionAfterEntities.get_Item(index).Count <= 0)
			{
				return true;
			}
			List<TaskEntityBase> list = conditionAfterEntities.get_Item(index);
			for (int i = 0; i < list.Count; i++)
			{
				TaskEntityBase taskEntityBase = list.get_Item(i);
				if (taskEntityBase is TaskEntityOpenStory taskEntityOpenStory)
				{
					taskEntityOpenStory.SetConditionStoryTrigger(taskStoryRangeEntryValidator);
				}
				exeEntitesQueue.Enqueue(taskEntityBase);
			}
			return true;
		}
		return false;
	}

	private bool CanExecuteNodeAfterAction()
	{
		TaskStore store = StoreManager.GetStore<TaskStore>();
		for (int i = 0; i < conditionEntities.Count; i++)
		{
			TaskEntityBase taskEntityBase = conditionEntities.get_Item(i);
			if (!taskEntityBase.IsComplate())
			{
				if (!taskEntityBase.IsUnneedCompleted())
				{
					return false;
				}
			}
			else if (!store.IsEntityComplate(taskId, nodeId, i))
			{
				return false;
			}
		}
		return true;
	}

	private bool TryExecuteNodeAfterAction()
	{
		if (toOverAction && allEntitysOver)
		{
			return true;
		}
		if (!CanExecuteNodeAfterAction())
		{
			return false;
		}
		canNextNode = false;
		toOverAction = true;
		allEntitysOver = true;
		ToTaskNodeAfterAction();
		return true;
	}

	private void ToTaskNodeAfterAction()
	{
		int num = 0;
		while (afterEntities.Count > 0 && num < afterEntities.Count)
		{
			if (conditionEntities.Count > 0 && afterEntities.get_Item(num) is TaskEntityOpenStory taskEntityOpenStory)
			{
				taskEntityOpenStory.SetConditionStoryTrigger(m_NodeStoryRangeEntryValidator);
			}
			exeEntitesQueue.Enqueue(afterEntities.get_Item(num));
			num++;
		}
		ToExecuteTaskEntity(ETaskTryExecuteType.TaskNodeAfter);
	}

	private OnNetMsgCallback GuardPhaseCallback(ETaskTryExecuteType phase, OnNetMsgCallback callback)
	{
		int nodeGeneration = m_nodeGeneration;
		int requestVersion = ++m_phaseRequestVersion;
		TaskExecuteContentHandler executeHandler = m_taskCore.GetBaseHandle<TaskExecuteContentHandler>();
		int sessionGeneration = ((executeHandler != null) ? executeHandler.CurrentSessionGeneration : 0);
		return (int errorCode, object msgData) =>
		{
			if (nodeData != null && nodeGeneration == m_nodeGeneration && requestVersion == m_phaseRequestVersion && m_ExecuteType == phase && executeHandler != null && executeHandler.IsTaskExecutionSessionValid(taskId, sessionGeneration))
			{
				m_phaseRequestVersion++;
				callback(errorCode, msgData);
			}
		};
	}
}
