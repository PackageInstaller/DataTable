using System.Collections.Generic;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class Task
{
	public int taskId { get; private set; }

	public Dictionary<int, TaskNode> nodes { get; private set; }

	public List<int> taskNodeIdList { get; private set; }

	public List<int> finishNodes { get; private set; }

	public List<int> newFinishNodes { get; private set; }

	public bool clientRecord { get; private set; }

	public bool clientTrace { get; private set; }

	public List<int> externParams { get; private set; }

	public long finalTime { get; private set; }

	public Dictionary<int, WorldObj> worldObjData { get; private set; }

	public bool isNew { get; set; }

	public Task(Protocal.Cs.Task task)
	{
		taskId = (int)task.taskId;
		nodes = new Dictionary<int, TaskNode>();
		taskNodeIdList = new List<int>();
		if (task.nodes != null && task.nodes.Count > 0)
		{
			for (int i = 0; i < task.nodes.Count; i++)
			{
				Protocal.Cs.TaskNode taskNode = task.nodes.get_Item(i);
				TaskNode value = new TaskNode(taskNode);
				nodes.Add((int)taskNode.nodeId, value);
				taskNodeIdList.Add((int)taskNode.nodeId);
			}
		}
		finishNodes = new List<int>();
		if (task.finishNodes != null && task.finishNodes.Length != 0)
		{
			for (int j = 0; j < task.finishNodes.Length; j++)
			{
				finishNodes.Add((int)task.finishNodes[j]);
			}
		}
		worldObjData = new Dictionary<int, WorldObj>();
		if (task.objs != null && task.objs.Count > 0)
		{
			for (int k = 0; k < task.objs.Count; k++)
			{
				int objId = (int)task.objs.get_Item(k).objId;
				worldObjData.set_Item(objId, task.objs.get_Item(k));
			}
		}
		externParams = new List<int>();
		if (task.externParams != null && task.externParams.Length != 0)
		{
			for (int l = 0; l < task.externParams.Length; l++)
			{
				int item = (int)task.externParams[l];
				externParams.Add(item);
			}
		}
		newFinishNodes = new List<int>();
		if (task.ShouldSerializeFinalTime() && task.finalTime != 0)
		{
			finalTime = task.finalTime;
		}
		else
		{
			finalTime = -1L;
		}
	}

	public void RefreshTaskData(Protocal.Cs.Task task)
	{
		taskNodeIdList.Clear();
		if (task.nodes != null && task.nodes.Count > 0)
		{
			for (int i = 0; i < task.nodes.Count; i++)
			{
				Protocal.Cs.TaskNode taskNode = task.nodes.get_Item(i);
				int nodeId = (int)taskNode.nodeId;
				if (nodes.ContainsKey(nodeId))
				{
					nodes.get_Item(nodeId).RefreshValue(taskNode);
				}
				else
				{
					nodes.set_Item(nodeId, new TaskNode(taskNode));
				}
				taskNodeIdList.Add((int)taskNode.nodeId);
			}
		}
		if (task.finishNodes != null && task.finishNodes.Length != 0)
		{
			newFinishNodes.Clear();
			if (finishNodes == null)
			{
				finishNodes = new List<int>();
			}
			for (int j = 0; j < task.finishNodes.Length; j++)
			{
				int num = (int)task.finishNodes[j];
				if (!finishNodes.Contains(num))
				{
					finishNodes.Add(num);
					newFinishNodes.Add(num);
				}
				if (nodes.ContainsKey(num))
				{
					nodes.Remove(num);
				}
			}
		}
		if (task.objs != null && task.objs.Count > 0)
		{
			for (int k = 0; k < task.objs.Count; k++)
			{
				int objId = (int)task.objs.get_Item(k).objId;
				worldObjData.set_Item(objId, task.objs.get_Item(k));
			}
		}
		if (task.ShouldSerializeFinalTime() && task.finalTime != 0)
		{
			finalTime = task.finalTime;
		}
		foreach (int newFinishNode in newFinishNodes)
		{
			ReportClientAdLogEvent(taskId, newFinishNode);
		}
	}

	private void ReportClientAdLogEvent(int finishTaskId, int finishNodeId)
	{
		if (finishTaskId == 106009 && finishNodeId == 3)
		{
			GameUtil.LogClientADEvent("tutorial_complete1");
		}
		else if (finishTaskId == 106010 && finishNodeId == 148)
		{
			GameUtil.LogClientADEvent("tutorial_complete2");
		}
		else if (finishTaskId == 106010 && finishNodeId == 127)
		{
			GameUtil.LogClientADEvent("tutorial_complete3");
		}
		else if (finishTaskId == 106015 && finishNodeId == 29)
		{
			GameUtil.LogClientADEvent("tutorial_complete4");
		}
	}
}
