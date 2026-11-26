using System;
using System.Collections.Generic;
using System.Text;
using Azur.Core.Collection;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization.FullSerializer;

public class DictionaryCache<TKey, TValue>
{
	private SharedListPool<object> m_Pool = new SharedListPool<object>(3000);

	private Dictionary<int, SharedList<object>> m_Cache = new Dictionary<int, SharedList<object>>();

	private List<int> m_SortedCapacity = new List<int>();

	private int leftCount => m_Pool.totalCount;

	private static int GetCapacity(Dictionary<TKey, TValue> dic)
	{
		return dic.EnsureCapacity(0);
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format("{0}: Count {1}, Capacity {2}", "m_Pool", m_Pool.totalCount, m_Pool.capacity));
		stringBuilder.AppendLine(string.Format("{0}: {1}", "m_Cache", m_Cache.Count));
		stringBuilder.AppendLine(string.Format("{0}: {1}", "m_SortedCapacity", m_SortedCapacity.Count));
		for (int i = 0; i < m_SortedCapacity.Count; i++)
		{
			stringBuilder.AppendLine($"  [{i}]: Capacity {m_SortedCapacity.get_Item(i)}, Count {m_Cache.get_Item(m_SortedCapacity.get_Item(i)).Count}");
		}
		return stringBuilder.ToString();
	}

	public void Collect(Dictionary<TKey, TValue> dic)
	{
		if (dic != null)
		{
			dic.Clear();
			int capacity = GetCapacity(dic);
			if (!m_Cache.TryGetValue(capacity, out var value))
			{
				value = AddNewCapacity(capacity);
			}
			value.Push(dic);
		}
	}

	private SharedList<object> AddNewCapacity(int capacity)
	{
		int num = m_SortedCapacity.BinarySearch(capacity);
		if (num >= 0)
		{
			throw new Exception("DictionaryCache Logic Error!");
		}
		num = ~num;
		m_SortedCapacity.Insert(num, capacity);
		SharedList<object> list = m_Pool.GetList();
		m_Cache.Add(capacity, list);
		return list;
	}

	public Dictionary<TKey, TValue> GetOne(int capacity)
	{
		Dictionary<TKey, TValue> dictionary;
		if (leftCount <= 0)
		{
			dictionary = new Dictionary<TKey, TValue>(capacity);
		}
		else
		{
			dictionary = TryGetOneInternal(capacity);
			if (dictionary == null)
			{
				int num = m_SortedCapacity.BinarySearch(capacity);
				if (num < 0)
				{
					num = ~num;
				}
				for (int i = num; i < m_SortedCapacity.Count; i++)
				{
					dictionary = TryPopAt(i);
					if (dictionary != null)
					{
						break;
					}
				}
				if (dictionary == null)
				{
					for (int i = num - 1; i >= 0; i--)
					{
						dictionary = TryPopAt(i);
						if (dictionary != null)
						{
							break;
						}
					}
					if (dictionary == null)
					{
						dictionary = new Dictionary<TKey, TValue>(capacity);
					}
				}
			}
		}
		return dictionary;
	}

	private Dictionary<TKey, TValue> TryPopAt(int index)
	{
		int key = m_SortedCapacity.get_Item(index);
		SharedList<object> sharedList = m_Cache.get_Item(key);
		if (sharedList.Count > 0)
		{
			return sharedList.Pop() as Dictionary<TKey, TValue>;
		}
		return null;
	}

	private Dictionary<TKey, TValue> TryGetOneInternal(int capacity)
	{
		if (m_Cache.TryGetValue(capacity, out var value) && value.Count > 0)
		{
			return value.Pop() as Dictionary<TKey, TValue>;
		}
		return null;
	}
}
