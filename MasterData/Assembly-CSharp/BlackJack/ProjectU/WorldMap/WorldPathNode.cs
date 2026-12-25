using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldPathNode
{
	public Vector3 m_position;

	public WayPointInfo m_wayPointInfo;

	public bool IsSameState(WorldPathNode p1)
	{
		return m_wayPointInfo == p1.m_wayPointInfo;
	}

	public float GetGoalHeuristic(WorldPathfinder p1)
	{
		return Vector3.Distance(p1.GoalNode.m_position, m_position);
	}

	public float GetCost(WorldPathfinder p1, WorldPathNode p2)
	{
		return Vector3.Distance(m_position, p2.m_position);
	}

	public void GetSuccessors(WorldPathfinder p1, WorldPathNode p2)
	{
		foreach (int allLinkedPoint in m_wayPointInfo.Config.AllLinkedPoints)
		{
			AddSuccessor(p1, allLinkedPoint, p2);
		}
	}

	private void AddSuccessor(WorldPathfinder p1, int p2, WorldPathNode p3)
	{
		if (p1.GetWaypoint(p2, out var p4, out var p5) && (p3 == null || p4 != p3.m_wayPointInfo) && ((p1.HasGoalNode() && p4 == p1.GoalNode.m_wayPointInfo) || p1.CanMoveToWaypoint(p2)))
		{
			WorldPathNode worldPathNode = p1.AllocatePathNode();
			worldPathNode.m_wayPointInfo = p4;
			worldPathNode.m_position = p5;
			p1.AddSuccessor(worldPathNode);
		}
	}
}
