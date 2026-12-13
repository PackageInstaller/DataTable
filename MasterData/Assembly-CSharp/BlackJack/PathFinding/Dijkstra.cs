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

		public FindingCtx(Queue<TouchedNode> _1)
		{
			m_touchedNodePool = _1;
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

	public void Initialize(IList<DJNode> _1)
	{
		int num = int.MinValue;
		foreach (DJNode item in _1)
		{
			num = ((num < item.m_id) ? item.m_id : num);
		}
		if (num > 65534)
		{
			throw new Exception("too much node for DJson");
		}
		m_allNode = new DJNode[num + 1];
		foreach (DJNode item2 in _1)
		{
			m_allNode[item2.m_id] = item2;
		}
	}

	public void AddNodes(IList<DJNode> _1)
	{
		int num = int.MinValue;
		foreach (DJNode item in _1)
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
		foreach (DJNode item2 in _1)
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

	private void MergeNode(DJNode _1, DJNode _1)
	{
		foreach (DJLink link in _1.m_links)
		{
			bool flag = true;
			foreach (DJLink link2 in _1.m_links)
			{
				if (link.m_toNodeId == link2.m_toNodeId)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				_1.m_links.Add(link);
			}
		}
	}

	public List<DJNode> FindPath(object _1, DJNode _1, out int _1)
	{
		_1 = 0;
		bool flag = false;
		FindingCtx findingCtx = (FindingCtx)_1;
		if (IsFindingCtxAlreadyTouchedNode(findingCtx, _1))
		{
			flag = true;
		}
		else
		{
			int num;
			do
			{
				num = StepPathFinding(findingCtx, _1);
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
			result = GetResultPath(findingCtx, _1, out _1);
		}
		return result;
	}

	public List<DJNode> FindPath(DJNode _1, DJNode _1, Func<DJNode, DJLink, int> _1 = null)
	{
		FindingCtx defaultFindingCtx = m_defaultFindingCtx;
		BeginPathFinding(defaultFindingCtx, _1, _1, 0);
		List<DJNode> result = FindPath(defaultFindingCtx, _1, out var _);
		m_defaultFindingCtx.Clear();
		return result;
	}

	public List<DJNode> FindPath(int _1, int _1, Func<DJNode, DJLink, int> _1 = null)
	{
		DJNode dJNode = m_allNode[_1];
		DJNode dJNode2 = m_allNode[_1];
		if (dJNode == null || dJNode2 == null)
		{
			return null;
		}
		return FindPath(dJNode, dJNode2, _1);
	}

	public List<DJNode> FindNodesWithinCost(object _1, int _1)
	{
		List<DJNode> list = new List<DJNode>();
		FindingCtx findingCtx = (FindingCtx)_1;
		if (_1 > 0)
		{
			while (StepPathFinding(findingCtx, null) != -1)
			{
			}
		}
		if (findingCtx.m_touchedNodes.Count != 0)
		{
			foreach (KeyValuePair<int, TouchedNode> touchedNode in findingCtx.m_touchedNodes)
			{
				if (touchedNode.Value.m_allCost <= _1)
				{
					list.Add(touchedNode.Value.m_node);
				}
			}
		}
		return list;
	}

	public List<DJNode> FindNodesWithinCost(DJNode _1, int _1, Func<DJNode, DJLink, int> _1 = null)
	{
		FindingCtx defaultFindingCtx = m_defaultFindingCtx;
		BeginPathFinding(defaultFindingCtx, _1, _1, _1);
		List<DJNode> result = FindNodesWithinCost(defaultFindingCtx, _1);
		m_defaultFindingCtx.Clear();
		return result;
	}

	public List<DJNode> FindNodesWithinCost(int _1, int _1, Func<DJNode, DJLink, int> _1 = null)
	{
		DJNode dJNode = m_allNode[_1];
		if (dJNode == null)
		{
			return null;
		}
		return FindNodesWithinCost(dJNode, _1, _1);
	}

	public List<KeyValuePair<DJNode, int>> FindNodeWithinCostWithExInfo(object _1, int _1)
	{
		List<KeyValuePair<DJNode, int>> list = new List<KeyValuePair<DJNode, int>>();
		FindingCtx findingCtx = (FindingCtx)_1;
		if (_1 > 0)
		{
			while (StepPathFinding(findingCtx, null) != -1)
			{
			}
		}
		if (findingCtx.m_touchedNodes.Count != 0)
		{
			foreach (KeyValuePair<int, TouchedNode> touchedNode in findingCtx.m_touchedNodes)
			{
				if (touchedNode.Value.m_allCost <= _1)
				{
					list.Add(new KeyValuePair<DJNode, int>(touchedNode.Value.m_node, touchedNode.Value.m_allCost));
				}
			}
		}
		return list;
	}

	public List<DJNode> FindNodesEqualCost(DJNode _1, int _1, Func<DJNode, DJLink, int> _1 = null)
	{
		FindingCtx defaultFindingCtx = m_defaultFindingCtx;
		BeginPathFinding(defaultFindingCtx, _1, _1, _1);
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
				if (touchedNode.Value.m_allCost == _1)
				{
					list.Add(touchedNode.Value.m_node);
				}
			}
		}
		m_defaultFindingCtx.Clear();
		return list;
	}

	public List<DJNode> FindNodesEqualCost(int _1, int _1, Func<DJNode, DJLink, int> _1 = null)
	{
		DJNode dJNode = m_allNode[_1];
		if (dJNode == null)
		{
			return null;
		}
		return FindNodesEqualCost(dJNode, _1, _1);
	}

	public List<DJNode>[] FindNodesWithinCostLimitGroupByCost(int _1, int _1, Func<DJNode, DJLink, int> _1 = null)
	{
		List<DJNode>[] array = new List<DJNode>[_1 + 1];
		for (int i = 0; i <= _1; i++)
		{
			array[i] = new List<DJNode>();
		}
		DJNode dJNode = m_allNode[_1];
		if (dJNode == null)
		{
			return array;
		}
		FindingCtx defaultFindingCtx = m_defaultFindingCtx;
		BeginPathFinding(defaultFindingCtx, dJNode, _1, _1);
		int num;
		do
		{
			num = StepPathFinding(defaultFindingCtx, null);
		}
		while (num != 1 && num != -1);
		foreach (KeyValuePair<int, TouchedNode> touchedNode in defaultFindingCtx.m_touchedNodes)
		{
			int allCost = touchedNode.Value.m_allCost;
			if (allCost >= 0 && allCost <= _1)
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

	private bool ProcessNodeLinks(FindingCtx _1, TouchedNode _1, int _1, Func<DJNode, DJLink, int> _1, int _1, Action<DJNode, int, bool> _1 = null)
	{
		foreach (DJLink link in _1.m_node.m_links)
		{
			if (GetDJNodeById(link.m_toNodeId) == null)
			{
				continue;
			}
			int num = _1?.Invoke(_1.m_node, link) ?? link.m_cost;
			if (num >= int.MaxValue)
			{
				continue;
			}
			int num2 = GetTouchedNodePathAllCost(_1, _1) + num;
			if (_1 != 0 && num2 > _1)
			{
				continue;
			}
			if (_1.m_touchedNodes.TryGetValue(link.m_toNodeId, out var value))
			{
				if (GetTouchedNodePathAllCost(_1, value) > num2)
				{
					value.m_cost = num;
					value.m_fromNode = _1;
					_1.m_pathVersion++;
					_1?.Invoke(value.m_node, num2, arg3: false);
				}
				continue;
			}
			TouchedNode touchedNode = AllocTouchedNode();
			touchedNode.m_node = m_allNode[link.m_toNodeId];
			touchedNode.m_cost = num;
			touchedNode.m_fromNode = _1;
			touchedNode.m_allCost = _1.m_allCost + touchedNode.m_cost;
			touchedNode.m_allCostPathVersion = _1.m_pathVersion;
			_1.m_touchedNodes.set_Item(touchedNode.m_node.m_id, touchedNode);
			AddNodeToOpenList(_1, touchedNode);
			_1?.Invoke(touchedNode.m_node, num2, arg3: true);
			if (_1 < 0 || touchedNode.m_node.m_id != _1)
			{
				continue;
			}
			return true;
		}
		return false;
	}

	private void AddNodeToOpenListSorted(FindingCtx _1, TouchedNode _1)
	{
		LinkedListNode<TouchedNode> linkedListNode = null;
		for (LinkedListNode<TouchedNode> linkedListNode2 = _1.m_openNodeQueue.First; linkedListNode2 != null; linkedListNode2 = linkedListNode2.Next)
		{
			if (linkedListNode2.Value.m_allCost > _1.m_allCost)
			{
				linkedListNode = linkedListNode2;
				break;
			}
		}
		if (linkedListNode == null)
		{
			_1.m_openNodeQueue.AddLast(_1);
		}
		else
		{
			_1.m_openNodeQueue.AddBefore(linkedListNode, _1);
		}
	}

	private void AddNodeToOpenList(FindingCtx _1, TouchedNode _1)
	{
		_1.m_openNodeQueue.AddLast(_1);
	}

	private LinkedListNode<TouchedNode> PeekMinOpenNode(FindingCtx _1)
	{
		LinkedListNode<TouchedNode> linkedListNode = null;
		if (_1.m_openNodeQueue.Count == 0)
		{
			return null;
		}
		LinkedListNode<TouchedNode> first = _1.m_openNodeQueue.First;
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
			_1.m_openNodeQueue.Remove(linkedListNode);
		}
		return linkedListNode;
	}

	private int GetTouchedNodePathAllCost(FindingCtx _1, TouchedNode _1)
	{
		if (_1.m_pathVersion == _1.m_allCostPathVersion)
		{
			return _1.m_allCost;
		}
		int num = _1.m_cost;
		for (TouchedNode fromNode = _1.m_fromNode; fromNode != null; fromNode = fromNode.m_fromNode)
		{
			num += fromNode.m_cost;
		}
		_1.m_allCost = num;
		_1.m_allCostPathVersion = _1.m_pathVersion;
		return _1.m_allCost;
	}

	private List<DJNode> GetResultPath(FindingCtx _1, DJNode _1, out int _1)
	{
		List<DJNode> list = new List<DJNode>();
		TouchedNode touchedNode = _1.m_touchedNodes.get_Item(_1.m_id);
		_1 = touchedNode.m_allCost;
		while (touchedNode != null)
		{
			list.Add(touchedNode.m_node);
			touchedNode = touchedNode.m_fromNode;
		}
		list.Reverse();
		return list;
	}

	private DJNode GetDJNodeById(int _1)
	{
		if (_1 >= m_allNode.Length)
		{
			return null;
		}
		return m_allNode[_1];
	}

	public object BeginPathFinding(int _1, Func<DJNode, DJLink, int> _1, int _1, Action<DJNode, int, bool> _1)
	{
		DJNode dJNode = m_allNode[_1];
		if (dJNode == null)
		{
			return null;
		}
		FindingCtx findingCtx = new FindingCtx(m_touchedNodePool);
		if (BeginPathFinding(findingCtx, dJNode, _1, _1, _1))
		{
			return findingCtx;
		}
		return null;
	}

	private bool BeginPathFinding(FindingCtx _1, DJNode _1, Func<DJNode, DJLink, int> _1, int _1, Action<DJNode, int, bool> _1 = null)
	{
		_1.m_costCalc = _1;
		_1.m_costLimit = _1;
		_1.m_onNodeTouched = _1;
		_1.m_pathVersion = 1;
		TouchedNode touchedNode = AllocTouchedNode();
		touchedNode.m_node = _1;
		touchedNode.m_fromNode = null;
		touchedNode.m_cost = 0;
		touchedNode.m_allCost = 0;
		touchedNode.m_allCostPathVersion = _1.m_pathVersion;
		_1.m_openNodeQueue.AddLast(touchedNode);
		_1.m_touchedNodes.set_Item(touchedNode.m_node.m_id, touchedNode);
		return true;
	}

	public int StepPathFinding(object _1, DJNode _1)
	{
		FindingCtx findingCtx = (FindingCtx)_1;
		if (findingCtx.m_openNodeQueue.Count <= 0)
		{
			return -1;
		}
		TouchedNode value = PeekMinOpenNode(findingCtx).Value;
		int num = _1?.m_id ?? 0;
		if (!ProcessNodeLinks(findingCtx, value, num, findingCtx.m_costCalc, findingCtx.m_costLimit, findingCtx.m_onNodeTouched))
		{
			return 0;
		}
		return 1;
	}

	public void EndPathFinding(object _1)
	{
		((FindingCtx)_1).Clear();
	}

	private bool IsFindingCtxAlreadyTouchedNode(FindingCtx _1, DJNode _1)
	{
		return _1.m_touchedNodes.ContainsKey(_1.m_id);
	}
}
