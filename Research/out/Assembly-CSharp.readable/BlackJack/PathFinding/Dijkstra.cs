using System;
using System.Collections.Generic;

namespace BlackJack.PathFinding;

public class Dijkstra
{
	private class TouchedNode
	{
		public DJNode m_node;

		public TouchedNode m_fromNode;

		public int m_cost;

		public int m_allCost;

		public int m_allCostPathVersion;
	}

	private class FindingCtx
	{
		public int m_pathVersion;

		public Func<DJNode, DJLink, int> m_costCalc;

		public int m_costLimit;

		public Action<DJNode, int, bool> m_onNodeTouched;

		public readonly LinkedList<TouchedNode> m_openNodeQueue = new LinkedList<TouchedNode>();

		public readonly Dictionary<int, TouchedNode> m_touchedNodes = new Dictionary<int, TouchedNode>();

		private readonly Queue<TouchedNode> m_touchedNodePool;

		public FindingCtx(Queue<TouchedNode> p1)
		{
			m_touchedNodePool = p1;
		}

		public void Clear()
		{
			foreach (KeyValuePair<int, TouchedNode> touchedNode in m_touchedNodes)
			{
				m_touchedNodePool.Enqueue(touchedNode.Value);
			}
			m_pathVersion = 0;
			m_costCalc = null;
			m_onNodeTouched = null;
			m_openNodeQueue.Clear();
			m_touchedNodes.Clear();
		}
	}

	private DJNode[] m_allNode;

	private readonly Queue<TouchedNode> m_touchedNodePool;

	private readonly FindingCtx m_defaultFindingCtx;

	public Dijkstra()
	{
		m_touchedNodePool = new Queue<TouchedNode>(64);
		m_defaultFindingCtx = new FindingCtx(m_touchedNodePool);
	}

	public void Initialize(IList<DJNode> p1)
	{
		int num = int.MinValue;
		foreach (DJNode item in p1)
		{
			num = ((num < item.m_id) ? item.m_id : num);
		}
		if (num > 65534)
		{
			throw new Exception("too much node for DJson");
		}
		m_allNode = new DJNode[num + 1];
		foreach (DJNode item2 in p1)
		{
			m_allNode[item2.m_id] = item2;
		}
	}

	public void AddNodes(IList<DJNode> p1)
	{
		int num = int.MinValue;
		foreach (DJNode item in p1)
		{
			num = ((num < item.m_id) ? item.m_id : num);
		}
		if (num > 65534)
		{
			throw new Exception("too much node for DJson");
		}
		if (m_allNode.Length < num + 1)
		{
			Array.Resize(ref m_allNode, num + 1);
		}
		foreach (DJNode item2 in p1)
		{
			if (m_allNode[item2.m_id] == null)
			{
				m_allNode[item2.m_id] = item2;
			}
			else
			{
				MergeNode(m_allNode[item2.m_id], item2);
			}
		}
	}

	private void MergeNode(DJNode p1, DJNode p2)
	{
		foreach (DJLink link in p2.m_links)
		{
			bool flag = true;
			foreach (DJLink link2 in p1.m_links)
			{
				if (link.m_toNodeId == link2.m_toNodeId)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				p1.m_links.Add(link);
			}
		}
	}

	public List<DJNode> FindPath(object p1, DJNode p2, out int p3)
	{
		p3 = 0;
		bool flag = false;
		FindingCtx p4 = (FindingCtx)p1;
		if (IsFindingCtxAlreadyTouchedNode(p4, p2))
		{
			flag = true;
		}
		else
		{
			int num;
			do
			{
				num = StepPathFinding(p4, p2);
				if (num == 1)
				{
					flag = true;
					break;
				}
			}
			while (num != -1);
		}
		List<DJNode> result = null;
		if (flag)
		{
			result = GetResultPath(p4, p2, out p3);
		}
		return result;
	}

	public List<DJNode> FindPath(DJNode p1, DJNode p2, Func<DJNode, DJLink, int> p3 = null)
	{
		FindingCtx defaultFindingCtx = m_defaultFindingCtx;
		BeginPathFinding(defaultFindingCtx, p1, p3, 0);
		List<DJNode> result = FindPath(defaultFindingCtx, p2, out var _);
		m_defaultFindingCtx.Clear();
		return result;
	}

	public List<DJNode> FindPath(int p1, int p2, Func<DJNode, DJLink, int> p3 = null)
	{
		DJNode dJNode = m_allNode[p1];
		DJNode dJNode2 = m_allNode[p2];
		if (dJNode == null || dJNode2 == null)
		{
			return null;
		}
		return FindPath(dJNode, dJNode2, p3);
	}

	public List<DJNode> FindNodesWithinCost(object p1, int p2)
	{
		List<DJNode> list = new List<DJNode>();
		FindingCtx findingCtx = (FindingCtx)p1;
		if (p2 > 0)
		{
			while (StepPathFinding(findingCtx, null) != -1)
			{
			}
		}
		if (findingCtx.m_touchedNodes.Count != 0)
		{
			foreach (KeyValuePair<int, TouchedNode> touchedNode in findingCtx.m_touchedNodes)
			{
				if (touchedNode.Value.m_allCost <= p2)
				{
					list.Add(touchedNode.Value.m_node);
				}
			}
		}
		return list;
	}

	public List<DJNode> FindNodesWithinCost(DJNode p1, int p2, Func<DJNode, DJLink, int> p3 = null)
	{
		FindingCtx defaultFindingCtx = m_defaultFindingCtx;
		BeginPathFinding(defaultFindingCtx, p1, p3, p2);
		List<DJNode> result = FindNodesWithinCost(defaultFindingCtx, p2);
		m_defaultFindingCtx.Clear();
		return result;
	}

	public List<DJNode> FindNodesWithinCost(int p1, int p2, Func<DJNode, DJLink, int> p3 = null)
	{
		DJNode dJNode = m_allNode[p1];
		if (dJNode == null)
		{
			return null;
		}
		return FindNodesWithinCost(dJNode, p2, p3);
	}

	public List<KeyValuePair<DJNode, int>> FindNodeWithinCostWithExInfo(object p1, int p2)
	{
		List<KeyValuePair<DJNode, int>> list = new List<KeyValuePair<DJNode, int>>();
		FindingCtx findingCtx = (FindingCtx)p1;
		if (p2 > 0)
		{
			while (StepPathFinding(findingCtx, null) != -1)
			{
			}
		}
		if (findingCtx.m_touchedNodes.Count != 0)
		{
			foreach (KeyValuePair<int, TouchedNode> touchedNode in findingCtx.m_touchedNodes)
			{
				if (touchedNode.Value.m_allCost <= p2)
				{
					list.Add(new KeyValuePair<DJNode, int>(touchedNode.Value.m_node, touchedNode.Value.m_allCost));
				}
			}
		}
		return list;
	}

	public List<DJNode> FindNodesEqualCost(DJNode p1, int p2, Func<DJNode, DJLink, int> p3 = null)
	{
		FindingCtx defaultFindingCtx = m_defaultFindingCtx;
		BeginPathFinding(defaultFindingCtx, p1, p3, p2);
		int num;
		do
		{
			num = StepPathFinding(defaultFindingCtx, null);
		}
		while (num != 1 && num != -1);
		List<DJNode> list = null;
		if (defaultFindingCtx.m_touchedNodes.Count != 0)
		{
			list = new List<DJNode>();
			foreach (KeyValuePair<int, TouchedNode> touchedNode in defaultFindingCtx.m_touchedNodes)
			{
				if (touchedNode.Value.m_allCost == p2)
				{
					list.Add(touchedNode.Value.m_node);
				}
			}
		}
		m_defaultFindingCtx.Clear();
		return list;
	}

	public List<DJNode> FindNodesEqualCost(int p1, int p2, Func<DJNode, DJLink, int> p3 = null)
	{
		DJNode dJNode = m_allNode[p1];
		if (dJNode == null)
		{
			return null;
		}
		return FindNodesEqualCost(dJNode, p2, p3);
	}

	public List<DJNode>[] FindNodesWithinCostLimitGroupByCost(int p1, int p2, Func<DJNode, DJLink, int> p3 = null)
	{
		List<DJNode>[] array = new List<DJNode>[p2 + 1];
		for (int i = 0; i <= p2; i++)
		{
			array[i] = new List<DJNode>();
		}
		DJNode dJNode = m_allNode[p1];
		if (dJNode == null)
		{
			return array;
		}
		FindingCtx defaultFindingCtx = m_defaultFindingCtx;
		BeginPathFinding(defaultFindingCtx, dJNode, p3, p2);
		int num;
		do
		{
			num = StepPathFinding(defaultFindingCtx, null);
		}
		while (num != 1 && num != -1);
		foreach (KeyValuePair<int, TouchedNode> touchedNode in defaultFindingCtx.m_touchedNodes)
		{
			int allCost = touchedNode.Value.m_allCost;
			if (allCost >= 0 && allCost <= p2)
			{
				array[allCost].Add(touchedNode.Value.m_node);
			}
		}
		m_defaultFindingCtx.Clear();
		return array;
	}

	private TouchedNode AllocTouchedNode()
	{
		TouchedNode touchedNode = null;
		if (m_touchedNodePool.Count > 0)
		{
			touchedNode = m_touchedNodePool.Dequeue();
		}
		if (touchedNode == null)
		{
			touchedNode = new TouchedNode();
		}
		touchedNode.m_allCost = 0;
		touchedNode.m_allCostPathVersion = 0;
		touchedNode.m_fromNode = null;
		touchedNode.m_cost = 0;
		touchedNode.m_node = null;
		return touchedNode;
	}

	private bool ProcessNodeLinks(FindingCtx p1, TouchedNode p2, int p3, Func<DJNode, DJLink, int> p4, int p5, Action<DJNode, int, bool> p6 = null)
	{
		foreach (DJLink link in p2.m_node.m_links)
		{
			if (GetDJNodeById(link.m_toNodeId) == null)
			{
				continue;
			}
			int num = p4?.Invoke(p2.m_node, link) ?? link.m_cost;
			if (num >= int.MaxValue)
			{
				continue;
			}
			int num2 = GetTouchedNodePathAllCost(p1, p2) + num;
			if (p5 != 0 && num2 > p5)
			{
				continue;
			}
			if (p1.m_touchedNodes.TryGetValue(link.m_toNodeId, out var value))
			{
				if (GetTouchedNodePathAllCost(p1, value) > num2)
				{
					value.m_cost = num;
					value.m_fromNode = p2;
					p1.m_pathVersion++;
					p6?.Invoke(value.m_node, num2, arg3: false);
				}
				continue;
			}
			TouchedNode touchedNode = AllocTouchedNode();
			touchedNode.m_node = m_allNode[link.m_toNodeId];
			touchedNode.m_cost = num;
			touchedNode.m_fromNode = p2;
			touchedNode.m_allCost = p2.m_allCost + touchedNode.m_cost;
			touchedNode.m_allCostPathVersion = p1.m_pathVersion;
			p1.m_touchedNodes.set_Item(touchedNode.m_node.m_id, touchedNode);
			AddNodeToOpenList(p1, touchedNode);
			p6?.Invoke(touchedNode.m_node, num2, arg3: true);
			if (p3 < 0 || touchedNode.m_node.m_id != p3)
			{
				continue;
			}
			return true;
		}
		return false;
	}

	private void AddNodeToOpenListSorted(FindingCtx p1, TouchedNode p2)
	{
		LinkedListNode<TouchedNode> linkedListNode = null;
		for (LinkedListNode<TouchedNode> linkedListNode2 = p1.m_openNodeQueue.First; linkedListNode2 != null; linkedListNode2 = linkedListNode2.Next)
		{
			if (linkedListNode2.Value.m_allCost > p2.m_allCost)
			{
				linkedListNode = linkedListNode2;
				break;
			}
		}
		if (linkedListNode == null)
		{
			p1.m_openNodeQueue.AddLast(p2);
		}
		else
		{
			p1.m_openNodeQueue.AddBefore(linkedListNode, p2);
		}
	}

	private void AddNodeToOpenList(FindingCtx p1, TouchedNode p2)
	{
		p1.m_openNodeQueue.AddLast(p2);
	}

	private LinkedListNode<TouchedNode> PeekMinOpenNode(FindingCtx p1)
	{
		LinkedListNode<TouchedNode> linkedListNode = null;
		if (p1.m_openNodeQueue.Count == 0)
		{
			return null;
		}
		LinkedListNode<TouchedNode> first = p1.m_openNodeQueue.First;
		int allCost = first.Value.m_allCost;
		linkedListNode = first;
		for (first = first.Next; first != null; first = first.Next)
		{
			if (first.Value.m_allCost < allCost)
			{
				linkedListNode = first;
				allCost = first.Value.m_allCost;
			}
		}
		if (linkedListNode != null)
		{
			p1.m_openNodeQueue.Remove(linkedListNode);
		}
		return linkedListNode;
	}

	private int GetTouchedNodePathAllCost(FindingCtx p1, TouchedNode p2)
	{
		if (p1.m_pathVersion == p2.m_allCostPathVersion)
		{
			return p2.m_allCost;
		}
		int num = p2.m_cost;
		for (TouchedNode fromNode = p2.m_fromNode; fromNode != null; fromNode = fromNode.m_fromNode)
		{
			num += fromNode.m_cost;
		}
		p2.m_allCost = num;
		p2.m_allCostPathVersion = p1.m_pathVersion;
		return p2.m_allCost;
	}

	private List<DJNode> GetResultPath(FindingCtx p1, DJNode p2, out int p3)
	{
		List<DJNode> list = new List<DJNode>();
		TouchedNode touchedNode = p1.m_touchedNodes.get_Item(p2.m_id);
		p3 = touchedNode.m_allCost;
		while (touchedNode != null)
		{
			list.Add(touchedNode.m_node);
			touchedNode = touchedNode.m_fromNode;
		}
		list.Reverse();
		return list;
	}

	private DJNode GetDJNodeById(int p1)
	{
		if (p1 >= m_allNode.Length)
		{
			return null;
		}
		return m_allNode[p1];
	}

	public object BeginPathFinding(int p1, Func<DJNode, DJLink, int> p2, int p3, Action<DJNode, int, bool> p4)
	{
		DJNode dJNode = m_allNode[p1];
		if (dJNode == null)
		{
			return null;
		}
		FindingCtx findingCtx = new FindingCtx(m_touchedNodePool);
		if (BeginPathFinding(findingCtx, dJNode, p2, p3, p4))
		{
			return findingCtx;
		}
		return null;
	}

	private bool BeginPathFinding(FindingCtx p1, DJNode p2, Func<DJNode, DJLink, int> p3, int p4, Action<DJNode, int, bool> p5 = null)
	{
		p1.m_costCalc = p3;
		p1.m_costLimit = p4;
		p1.m_onNodeTouched = p5;
		p1.m_pathVersion = 1;
		TouchedNode touchedNode = AllocTouchedNode();
		touchedNode.m_node = p2;
		touchedNode.m_fromNode = null;
		touchedNode.m_cost = 0;
		touchedNode.m_allCost = 0;
		touchedNode.m_allCostPathVersion = p1.m_pathVersion;
		p1.m_openNodeQueue.AddLast(touchedNode);
		p1.m_touchedNodes.set_Item(touchedNode.m_node.m_id, touchedNode);
		return true;
	}

	public int StepPathFinding(object p1, DJNode p2)
	{
		FindingCtx findingCtx = (FindingCtx)p1;
		if (findingCtx.m_openNodeQueue.Count <= 0)
		{
			return -1;
		}
		TouchedNode value = PeekMinOpenNode(findingCtx).Value;
		int p3 = p2?.m_id ?? 0;
		if (!ProcessNodeLinks(findingCtx, value, p3, findingCtx.m_costCalc, findingCtx.m_costLimit, findingCtx.m_onNodeTouched))
		{
			return 0;
		}
		return 1;
	}

	public void EndPathFinding(object p1)
	{
		((FindingCtx)p1).Clear();
	}

	private bool IsFindingCtxAlreadyTouchedNode(FindingCtx p1, DJNode p2)
	{
		return p1.m_touchedNodes.ContainsKey(p2.m_id);
	}
}
