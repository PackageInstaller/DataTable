using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.Task;

public class TaskFailedConditionNode : TaskNodeBase
{
	private readonly List<TaskEntityBase> conditionEntities = new List<TaskEntityBase>();

	private TaskFailConditionNodeData nodeData => GetNodeData<TaskFailConditionNodeData>();

	public override void NodeCreat()
	{
		base.NodeCreat();
	}

	public override void NodeInit(int taskId, TaskBaseNodeData nodeData)
	{
		base.NodeInit(taskId, nodeData);
		if (conditionEntities.Count <= 0)
		{
			SetTaskEntityContent(this.nodeData.conditionList, conditionEntities, taskId, nodeData.id, OnEntityExecuteConditionOver);
		}
	}

	public override void NodeDelete()
	{
		base.NodeDelete();
	}

	public override void NodeExecute()
	{
		base.NodeExecute();
		TryExecuteCondition();
	}

	public override void NodeCheck()
	{
		base.NodeCheck();
		TryExecuteCondition();
	}

	public override void NodeRefresh()
	{
		base.NodeRefresh();
		for (int i = 0; i < conditionEntities.Count; i++)
		{
			TaskEntityBase taskEntityBase = conditionEntities.get_Item(i);
			if (taskEntityBase != null && !taskEntityBase.IsComplate() && !taskEntityBase.IsStepOver())
			{
				taskEntityBase.Refresh();
			}
		}
		TryExecuteCondition();
	}

	public override void GetNodeProgress(List<TaskInfoData> result)
	{
		if (result == null)
		{
			return;
		}
		base.GetNodeProgress(result);
		for (int i = 0; i < conditionEntities.Count; i++)
		{
			TaskEntityBase taskEntityBase = conditionEntities.get_Item(i);
			if (taskEntityBase != null)
			{
				TaskInfoData progress = taskEntityBase.GetProgress();
				if (!progress.hideOptional)
				{
					result.Add(progress);
				}
			}
		}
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
				AddConditionTraceData(triggerData, conditionEntities.get_Item(i), isMerge: true);
			}
			return;
		}
		for (int j = 0; j < conditionEntities.Count; j++)
		{
			TaskEntityBase taskEntityBase = conditionEntities.get_Item(j);
			if (taskEntityBase != null)
			{
				TaskConditionBaseData contentData = taskEntityBase.GetContentData<TaskConditionBaseData>();
				if (contentData != null && contentData.index == index)
				{
					AddConditionTraceData(triggerData, taskEntityBase, isMerge: false);
					break;
				}
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		for (int i = 0; i < conditionEntities.Count; i++)
		{
			TaskEntityBase taskEntityBase = conditionEntities.get_Item(i);
			if (taskEntityBase != null)
			{
				taskEntityBase.Delete();
				ClassManager.Free(taskEntityBase);
			}
		}
		conditionEntities.Clear();
	}

	private void OnEntityExecuteConditionOver(bool isOver)
	{
		if (isOver)
		{
			TryExecuteCondition();
		}
	}

	private void TryExecuteCondition()
	{
		if (canNextNode)
		{
			return;
		}
		if (conditionEntities.Count <= 0)
		{
			SendTaskNodeOver();
			return;
		}
		for (int i = 0; i < conditionEntities.Count; i++)
		{
			TaskEntityBase taskEntityBase = conditionEntities.get_Item(i);
			if (taskEntityBase == null)
			{
				continue;
			}
			if (taskEntityBase.IsComplate())
			{
				taskEntityBase.Complate();
			}
			else if (!taskEntityBase.IsStepOver() && !taskEntityBase.IsUnneedCompleted())
			{
				if (!taskEntityBase.GetState())
				{
					taskEntityBase.Execute();
				}
				return;
			}
		}
		SendTaskNodeOver();
	}

	private void AddConditionTraceData(List<TaskMapTriggerData> triggerData, TaskEntityBase entity, bool isMerge)
	{
		if (entity == null || entity.IsComplate())
		{
			return;
		}
		TaskConditionBaseData contentData = entity.GetContentData<TaskConditionBaseData>();
		if (contentData != null)
		{
			if (contentData.useMultiData)
			{
				AddMultiTraceData(triggerData, contentData.mapDatas, isMerge);
			}
			else
			{
				AddSingleTraceData(triggerData, contentData.mapData, isMerge);
			}
		}
	}

	private void AddMultiTraceData(List<TaskMapTriggerData> triggerData, List<TaskMapTriggerData> mapDatas, bool isMerge)
	{
		if (mapDatas != null)
		{
			for (int i = 0; i < mapDatas.Count; i++)
			{
				AddSingleTraceData(triggerData, mapDatas.get_Item(i), isMerge);
			}
		}
	}

	private void AddSingleTraceData(List<TaskMapTriggerData> triggerData, TaskMapTriggerData mapData, bool isMerge)
	{
		if (mapData == null)
		{
			return;
		}
		if (!isMerge || !mapData.isNeedMerge)
		{
			triggerData.Add(mapData);
			return;
		}
		for (int i = 0; i < triggerData.Count; i++)
		{
			TaskMapTriggerData taskMapTriggerData = triggerData.get_Item(i);
			if (taskMapTriggerData != null && taskMapTriggerData.isNeedMerge && taskMapTriggerData.mergeId == mapData.mergeId && mapData.mergeId != 0)
			{
				return;
			}
		}
		triggerData.Add(mapData);
	}
}
