using System;
using System.Collections;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Azur.Gameplay.PhysicsSimulation;

public class RangeItemGridPartition : IClass
{
	internal class CheckEnumerator : IEnumerator<int>, IEnumerator, IDisposable
	{
		private Queue<LinkedList<int>> m_ListQueue = new Queue<LinkedList<int>>();

		private LinkedListNode<int> m_CurNode;

		public int Current => m_CurNode?.Value ?? 0;

		object IEnumerator.Current => Current;

		public void Dispose()
		{
			m_ListQueue.Clear();
			m_CurNode = null;
		}

		public bool MoveNext()
		{
			m_CurNode = m_CurNode?.Next;
			LinkedList<int> linkedList = default;
			while (m_CurNode == null && m_ListQueue.TryDequeue(ref linkedList))
			{
				m_CurNode = linkedList.First;
			}
			return m_CurNode != null;
		}

		public void Reset()
		{
			Dispose();
		}

		internal void AddList(LinkedList<int> list)
		{
			m_ListQueue.Enqueue(list);
		}
	}

	private float m_CellSize;

	private float m_SwitchThreshold;

	private PhysicsSimulationManager m_Manager;

	private Action<RangeItemGridPartition, int> m_OnItemOversize;

	private Dictionary<int, LinkedListNode<int>> m_SidNodeDic = new Dictionary<int, LinkedListNode<int>>();

	private Dictionary<int, Vector2Int> m_SidCellDic = new Dictionary<int, Vector2Int>();

	private Dictionary<Vector2Int, LinkedList<int>> m_Grid = new Dictionary<Vector2Int, LinkedList<int>>();

	private CheckEnumerator m_ReusableEnumerator = new CheckEnumerator();

	public uint objIndex { get; set; }

	public int version { get; set; }

	internal IEnumerable<int> itemSids => m_SidNodeDic.Keys;

	public void OnReset()
	{
		m_ReusableEnumerator.Dispose();
		m_CellSize = 0f;
		m_SwitchThreshold = 0f;
		m_OnItemOversize = null;
		if (m_Manager != null)
		{
			foreach (LinkedListNode<int> value in m_SidNodeDic.Values)
			{
				m_Manager.ReleaseLinkedListNode(value);
			}
			foreach (LinkedList<int> value2 in m_Grid.Values)
			{
				m_Manager.ReleaseLinkedList(value2);
			}
		}
		m_SidNodeDic.Clear();
		m_Grid.Clear();
		m_SidCellDic.Clear();
		m_Manager = null;
	}

	internal void Init(float size, float switchThreshold, Action<RangeItemGridPartition, int> onItemOversize)
	{
		m_Manager = Singleton<PhysicsSimulationManager>.Instance;
		m_CellSize = size;
		m_SwitchThreshold = Mathf.Clamp(switchThreshold, 0f, m_CellSize * 0.2f);
		m_OnItemOversize = onItemOversize;
	}

	internal bool RegisterRangeItem(IRangeItem item)
	{
		if (item == null)
		{
			return false;
		}
		int sid = item.GetSid();
		if (sid == 0)
		{
			return false;
		}
		if (m_SidNodeDic.ContainsKey(sid))
		{
			return false;
		}
		m_SidNodeDic.Add(sid, m_Manager.GetLinkedListNode(sid));
		Vector2Int cellFromPosition = GetCellFromPosition(item.transform.transform.position);
		AddToCell(sid, cellFromPosition);
		return true;
	}

	internal bool UnregisterRangeItem(IRangeItem item)
	{
		if (item == null)
		{
			return false;
		}
		int sid = item.GetSid();
		if (sid == 0)
		{
			return false;
		}
		if (m_SidNodeDic.TryGetValue(sid, out var value))
		{
			if (m_SidCellDic.TryGetValue(sid, out var value2))
			{
				RemoveFromCell(sid, value2);
			}
			m_SidNodeDic.Remove(sid);
			m_Manager.ReleaseLinkedListNode(value);
			return true;
		}
		return false;
	}

	internal IEnumerator<int> GetNearbyItems(Vector3 pos)
	{
		m_ReusableEnumerator.Dispose();
		Vector2Int cellFromPosition = GetCellFromPosition(pos);
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				Vector2Int key = cellFromPosition + new Vector2Int(i, j);
				if (m_Grid.TryGetValue(key, out var value))
				{
					m_ReusableEnumerator.AddList(value);
				}
			}
		}
		return m_ReusableEnumerator;
	}

	internal void RefreshItemCell(IRangeItem item)
	{
		int sid = item.GetSid();
		if (!m_SidCellDic.TryGetValue(sid, out var value))
		{
			return;
		}
		Vector3 position = item.transform.transform.position;
		if (item.gridSize > 0.5f * m_CellSize)
		{
			m_OnItemOversize?.Invoke(this, sid);
			return;
		}
		float num = (float)value.x * m_CellSize - m_SwitchThreshold;
		float num2 = (float)value.x * m_CellSize + m_CellSize + m_SwitchThreshold;
		float num3 = (float)value.y * m_CellSize - m_SwitchThreshold;
		float num4 = (float)value.y * m_CellSize + m_CellSize + m_SwitchThreshold;
		if (!(position.x >= num) || !(position.x <= num2) || !(position.z >= num3) || !(position.z <= num4))
		{
			Vector2Int cellFromPosition = GetCellFromPosition(position);
			if (cellFromPosition != value)
			{
				RemoveFromCell(sid, value);
				AddToCell(sid, cellFromPosition);
			}
		}
	}

	private Vector2Int GetCellFromPosition(Vector3 position)
	{
		int x = Mathf.FloorToInt(position.x / m_CellSize);
		int y = Mathf.FloorToInt(position.z / m_CellSize);
		return new Vector2Int(x, y);
	}

	private Vector2 GetCellCenterPos(Vector2Int cell)
	{
		return new Vector2(((float)cell.x + 0.5f) * m_CellSize, ((float)cell.y + 0.5f) * m_CellSize);
	}

	private void AddToCell(int sid, Vector2Int cell)
	{
		if (!m_Grid.TryGetValue(cell, out var value))
		{
			value = m_Manager.GetLinkedList();
			m_Grid.set_Item(cell, value);
		}
		value.AddLast(m_SidNodeDic.get_Item(sid));
		m_SidCellDic.set_Item(sid, cell);
	}

	private void RemoveFromCell(int sid, Vector2Int cell)
	{
		if (m_Grid.TryGetValue(cell, out var value))
		{
			value.Remove(m_SidNodeDic.get_Item(sid));
			if (value.Count == 0)
			{
				m_Manager.ReleaseLinkedList(value);
				m_Grid.Remove(cell);
			}
		}
		m_SidCellDic.Remove(sid);
	}
}
