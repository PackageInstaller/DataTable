using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.WorldMap;

public class WorldPathfinder
{
	public enum SearchState
	{
		NotInitialized,
		Searching,
		Succeeded,
		Failed
	}

	public class Node
	{
		public Node parent;

		public Node child;

		public float g;

		public float h;

		public float f;

		public WorldPathNode m_UserState;

		public Node()
		{
			Reinitialize();
		}

		public void Reinitialize()
		{
			parent = null;
			child = null;
			g = 0f;
			h = 0f;
			f = 0f;
		}
	}

	private LinkedList<Node> m_OpenList;

	private List<Node> m_ClosedList;

	private List<Node> m_Successors;

	private SearchState m_State;

	private int m_Steps;

	private Node m_Start;

	private Node m_Goal;

	private Node m_CurrentSolutionNode;

	private bool m_CancelRequest;

	private List<Node> m_NodePool;

	private int m_AllocateNodeCount;

	private List<WorldPathNode> m_PathNodePool;

	private int m_AllocatedPathNodeCount;

	private const int kPreallocatedNodes = 64;

	protected WorldMapTaskBase m_clientWorld;

	private bool m_isCheckWaypointStatus;

	public WorldPathNode StartNode => m_Start.m_UserState;

	public WorldPathNode GoalNode => m_Goal.m_UserState;

	public WorldPathfinder()
	{
		m_OpenList = new LinkedList<Node>();
		m_ClosedList = new List<Node>();
		m_Successors = new List<Node>();
		m_NodePool = new List<Node>(64);
		m_PathNodePool = new List<WorldPathNode>(64);
		for (int i = 0; i < 64; i++)
		{
			m_NodePool.Add(new Node());
			m_PathNodePool.Add(new WorldPathNode());
		}
	}

	public void Dispose()
	{
		if (m_OpenList != null)
		{
			m_OpenList.Clear();
			m_OpenList = null;
		}
		if (m_ClosedList != null)
		{
			m_ClosedList.Clear();
			m_ClosedList = null;
		}
		if (m_Successors != null)
		{
			m_Successors.Clear();
			m_Successors = null;
		}
		if (m_NodePool != null)
		{
			m_NodePool.Clear();
			m_NodePool = null;
		}
		if (m_PathNodePool != null)
		{
			m_PathNodePool.Clear();
			m_PathNodePool = null;
		}
		m_clientWorld = null;
	}

	private void SortedAddToOpenList(Node p1)
	{
		LinkedListNode<Node> linkedListNode = m_OpenList.First;
		while (linkedListNode != null && !(p1.f < linkedListNode.Value.f))
		{
			linkedListNode = linkedListNode.Next;
		}
		if (linkedListNode != null)
		{
			m_OpenList.AddBefore(linkedListNode, p1);
		}
		else
		{
			m_OpenList.AddLast(p1);
		}
	}

	private Node AllocateNode()
	{
		if (m_AllocateNodeCount >= m_NodePool.Count)
		{
			m_NodePool.Add(new Node());
		}
		Node node = m_NodePool.get_Item(m_AllocateNodeCount++);
		node.Reinitialize();
		return node;
	}

	public WorldPathNode AllocatePathNode()
	{
		if (m_AllocatedPathNodeCount >= m_PathNodePool.Count)
		{
			m_PathNodePool.Add(new WorldPathNode());
		}
		return m_PathNodePool.get_Item(m_AllocatedPathNodeCount++);
	}

	public void InitiatePathfind()
	{
		m_CancelRequest = false;
		m_AllocateNodeCount = 0;
		m_AllocatedPathNodeCount = 0;
	}

	public void CancelSearch()
	{
		m_CancelRequest = true;
	}

	public void SetStartAndGoalStates(WorldPathNode p1, WorldPathNode p2)
	{
		m_Start = AllocateNode();
		m_Goal = AllocateNode();
		m_Start.m_UserState = p1;
		m_Goal.m_UserState = p2;
		m_State = SearchState.Searching;
		m_Start.g = 0f;
		m_Start.h = m_Start.m_UserState.GetGoalHeuristic(this);
		m_Start.f = m_Start.g + m_Start.h;
		m_Start.parent = null;
		m_OpenList.AddLast(m_Start);
		m_Steps = 0;
	}

	public SearchState SearchStep()
	{
		if (m_State == SearchState.NotInitialized || m_State == SearchState.Succeeded || m_State == SearchState.Failed)
		{
			return m_State;
		}
		if (m_OpenList.Count == 0 || m_CancelRequest)
		{
			FreeSolutionNodes();
			m_State = SearchState.Failed;
			return m_State;
		}
		m_Steps++;
		Node value = m_OpenList.First.Value;
		m_OpenList.RemoveFirst();
		if (value.m_UserState.IsSameState(m_Goal.m_UserState))
		{
			m_Goal.parent = value.parent;
			m_Goal.g = value.g;
			if (!value.m_UserState.IsSameState(m_Start.m_UserState))
			{
				Node node = m_Goal;
				Node parent = m_Goal.parent;
				do
				{
					parent.child = node;
					node = parent;
					parent = parent.parent;
				}
				while (node != m_Start);
			}
			m_State = SearchState.Succeeded;
			return m_State;
		}
		m_Successors.Clear();
		value.m_UserState.GetSuccessors(this, (value.parent != null) ? value.parent.m_UserState : null);
		Node node2 = null;
		int count = m_Successors.Count;
		for (int i = 0; i < count; i++)
		{
			node2 = m_Successors.get_Item(i);
			float num = value.g + value.m_UserState.GetCost(this, node2.m_UserState);
			Node node3 = null;
			foreach (Node open in m_OpenList)
			{
				if (open.m_UserState.IsSameState(node2.m_UserState))
				{
					node3 = open;
					break;
				}
			}
			if (node3 != null && node3.g <= num)
			{
				continue;
			}
			int num2 = -1;
			int count2 = m_ClosedList.Count;
			for (int j = 0; j < count2; j++)
			{
				if (m_ClosedList.get_Item(j).m_UserState.IsSameState(node2.m_UserState))
				{
					num2 = j;
					break;
				}
			}
			if (num2 < 0 || !(m_ClosedList.get_Item(num2).g <= num))
			{
				node2.parent = value;
				node2.g = num;
				node2.h = node2.m_UserState.GetGoalHeuristic(this);
				node2.f = node2.g + node2.h;
				if (num2 >= 0)
				{
					m_ClosedList.RemoveAt(num2);
				}
				if (node3 != null)
				{
					m_OpenList.Remove(node3);
				}
				SortedAddToOpenList(node2);
			}
		}
		m_ClosedList.Add(value);
		return m_State;
	}

	public void AddSuccessor(WorldPathNode p1)
	{
		Node node = AllocateNode();
		node.m_UserState = p1;
		m_Successors.Add(node);
	}

	public WorldPathNode GetSolutionStart()
	{
		m_CurrentSolutionNode = m_Start;
		if (m_Start != null)
		{
			return m_Start.m_UserState;
		}
		return null;
	}

	public WorldPathNode GetSolutionNext()
	{
		if (m_CurrentSolutionNode != null && m_CurrentSolutionNode.child != null)
		{
			Node child = m_CurrentSolutionNode.child;
			m_CurrentSolutionNode = m_CurrentSolutionNode.child;
			return child.m_UserState;
		}
		return null;
	}

	public void FreeSolutionNodes()
	{
		m_OpenList.Clear();
		m_ClosedList.Clear();
		m_Successors.Clear();
	}

	public bool HasStartNode()
	{
		return m_Start != null;
	}

	public bool HasGoalNode()
	{
		return m_Goal != null;
	}

	public bool GetWaypoint(int p1, out WayPointInfo p2, out Vector3 p3)
	{
		p2 = null;
		p3 = Vector3.zero;
		if (m_clientWorld == null)
		{
			return false;
		}
		WorldMapWayPointBaseController wayPoint = m_clientWorld.GetWayPoint(p1);
		if (wayPoint != null)
		{
			p2 = wayPoint.WayPointInfo;
			p3 = wayPoint.transform.position;
			return true;
		}
		return false;
	}

	public bool CanMoveToWaypoint(int p1)
	{
		WorldMapWayPointBaseController wayPoint = m_clientWorld.GetWayPoint(p1);
		if (wayPoint != null)
		{
			WayPointState getState = wayPoint.GetState;
			if (m_isCheckWaypointStatus)
			{
				if (getState != WayPointState.Completed)
				{
					return getState == WayPointState.Unlock;
				}
				return true;
			}
			if (getState != WayPointState.Completed && getState != WayPointState.Unlock)
			{
				return getState == WayPointState.Display;
			}
			return true;
		}
		return false;
	}

	public bool FindPath(WorldMapTaskBase p1, int p2, int p3, List<int> p4, bool p5)
	{
		InitiatePathfind();
		m_clientWorld = p1;
		m_isCheckWaypointStatus = p5;
		if (!GetWaypoint(p2, out var p6, out var p7))
		{
			return false;
		}
		if (!GetWaypoint(p3, out var p8, out var p9))
		{
			return false;
		}
		WorldPathNode worldPathNode = AllocatePathNode();
		worldPathNode.m_wayPointInfo = p6;
		worldPathNode.m_position = p7;
		WorldPathNode worldPathNode2 = AllocatePathNode();
		worldPathNode2.m_wayPointInfo = p8;
		worldPathNode2.m_position = p9;
		SetStartAndGoalStates(worldPathNode, worldPathNode2);
		do
		{
			SearchStep();
		}
		while (m_State == SearchState.Searching);
		if (m_State == SearchState.Succeeded)
		{
			WorldPathNode solutionStart = GetSolutionStart();
			p4.Add(solutionStart.m_wayPointInfo.m_id);
			while (true)
			{
				solutionStart = GetSolutionNext();
				if (solutionStart == null)
				{
					break;
				}
				p4.Add(solutionStart.m_wayPointInfo.m_id);
			}
			FreeSolutionNodes();
			return true;
		}
		return false;
	}
}
