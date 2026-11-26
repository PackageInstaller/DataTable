using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Struct;

public class PriorityQueue<T> where T : IComparable<T>
{
	private List<T> m_heap = new List<T>();

	public bool isHighPriorityFirst { get; private set; }

	public int count => m_heap.Count;

	public PriorityQueue(bool highPriorityFirst = true)
	{
		isHighPriorityFirst = highPriorityFirst;
	}

	public bool Compare(T a, T b)
	{
		if (b == null)
		{
			return true;
		}
		int num = a.CompareTo(b);
		if (!isHighPriorityFirst)
		{
			return num <= 0;
		}
		return num >= 0;
	}

	public void Enqueue(T state)
	{
		if (state == null || Contains(state))
		{
			return;
		}
		m_heap.Add(state);
		int num = m_heap.Count - 1;
		while (num > 0)
		{
			int num2 = (num - 1) / 2;
			if (Compare(m_heap.get_Item(num), m_heap.get_Item(num2)))
			{
				Swap(num, num2);
				num = num2;
				continue;
			}
			break;
		}
	}

	public T Dequeue()
	{
		if (m_heap.Count == 0)
		{
			return default;
		}
		T result = m_heap.get_Item(0);
		int num = m_heap.Count - 1;
		if (num > 0)
		{
			m_heap.set_Item(0, m_heap.get_Item(num));
		}
		m_heap.RemoveAt(num);
		if (m_heap.Count > 0)
		{
			HeapifyDown(0);
		}
		return result;
	}

	private void HeapifyDown(int index)
	{
		int num = index;
		while (true)
		{
			int num2 = 2 * num + 1;
			int num3 = 2 * num + 2;
			int num4 = num;
			if (num2 < count && !Compare(m_heap.get_Item(num4), m_heap.get_Item(num2)))
			{
				num4 = num2;
			}
			if (num3 < count && !Compare(m_heap.get_Item(num4), m_heap.get_Item(num3)))
			{
				num4 = num3;
			}
			if (num4 != num)
			{
				Swap(num, num4);
				num = num4;
				continue;
			}
			break;
		}
	}

	public bool Remove(T state)
	{
		int num = m_heap.FindIndex((T x) => x.Equals(state));
		if (num < 0)
		{
			return false;
		}
		int num2 = m_heap.Count - 1;
		if (num == num2)
		{
			m_heap.RemoveAt(num2);
			return true;
		}
		m_heap.set_Item(num, m_heap.get_Item(num2));
		m_heap.RemoveAt(num2);
		HeapifyDown(num);
		return true;
	}

	public bool Contains(T state)
	{
		return m_heap.Contains(state);
	}

	private void Swap(int i, int j)
	{
		T value = m_heap.get_Item(i);
		m_heap.set_Item(i, m_heap.get_Item(j));
		m_heap.set_Item(j, value);
	}

	public void Clear()
	{
		m_heap.Clear();
	}
}
