using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class TaskNode
{
	public List<int> nodeValues { get; private set; }

	public int nodeId { get; private set; }

	public bool clientBefore { get; private set; }

	public List<bool> clientAfters { get; private set; }

	public bool clientNodeAfter { get; private set; }

	public int TargetWaypointId { get; private set; }

	public TaskNode(Protocal.Cs.TaskNode node)
	{
		nodeValues = new List<int>();
		nodeId = (int)node.nodeId;
		clientBefore = node.clientBefore;
		clientAfters = new List<bool>();
		clientNodeAfter = false;
		TargetWaypointId = -1;
		RefreshValue(node);
	}

	public void RefreshValue(Protocal.Cs.TaskNode node)
	{
		if (node.nodeValues != null && node.nodeValues.Length != 0)
		{
			nodeValues.Clear();
			for (int i = 0; i < node.nodeValues.Length; i++)
			{
				nodeValues.Add((int)node.nodeValues[i]);
			}
		}
		if (node.clientCondAfters != null && node.clientCondAfters.Length != 0)
		{
			clientAfters.Clear();
			for (int j = 0; j < node.clientCondAfters.Length; j++)
			{
				clientAfters.Add(node.clientCondAfters[j]);
			}
		}
		clientBefore = node.clientBefore;
		TargetWaypointId = (int)node.targetWaypointId;
	}
}
