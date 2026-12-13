using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldPathNode
{
	public Vector3 m_position;

	public WayPointInfo m_wayPointInfo;

	public bool IsSameState(WorldPathNode _1)
	{
		return m_wayPointInfo == _1.m_wayPointInfo;
	}

	public float GetGoalHeuristic(WorldPathfinder _1)
	{
		return Vector3.Distance(_1.GoalNode.m_position, m_position);
	}

	public float GetCost(WorldPathfinder _1, WorldPathNode _1)
	{
		return Vector3.Distance(m_position, _1.m_position);
	}

	public void GetSuccessors(WorldPathfinder _1, WorldPathNode _1)
	{
		foreach (int allLinkedPoint in m_wayPointInfo.Config.AllLinkedPoints)
		{
			AddSuccessor(_1, allLinkedPoint, _1);
		}
	}

	private void AddSuccessor(WorldPathfinder _1, int _1, WorldPathNode _1)
	{
		if (_1.GetWaypoint(_1, out var _2, out var _3) && (_1 == null || _2 != _1.m_wayPointInfo) && ((_1.HasGoalNode() && _2 == _1.GoalNode.m_wayPointInfo) || _1.CanMoveToWaypoint(_1)))
		{
			WorldPathNode worldPathNode = _1.AllocatePathNode();
			worldPathNode.m_wayPointInfo = _2;
			worldPathNode.m_position = _3;
			_1.AddSuccessor(worldPathNode);
		}
	}
}
