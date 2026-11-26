using System;
using System.Collections.Generic;

namespace AzurEngine.Streamix.Utils;

public sealed class IdAllocator
{
	private int m_NextId;

	private readonly Stack<int> m_FreeIds = new Stack<int>();

	private readonly List<int> m_PendingIds = new List<int>();

	private bool[] m_ActiveFlags;

	private int m_ActiveCount;

	public int ActiveCount => m_ActiveCount;

	public int PendingCount => m_PendingIds.Count;

	public int FreeCount => m_FreeIds.Count;

	public int NextId => m_NextId;

	public int FlagCapacity => m_ActiveFlags?.Length ?? 0;

	public IdAllocatorStats GetStats()
	{
		return new IdAllocatorStats
		{
			Active = m_ActiveCount,
			Free = m_FreeIds.Count,
			Pending = m_PendingIds.Count,
			NextId = m_NextId,
			FlagCapacity = (m_ActiveFlags?.Length ?? 0)
		};
	}

	public IdAllocator(int initialCapacity = 64)
	{
		m_ActiveFlags = new bool[initialCapacity];
	}

	public int Allocate()
	{
		int num;
		if (m_FreeIds.Count > 0)
		{
			num = m_FreeIds.Pop();
		}
		else
		{
			num = m_NextId++;
			EnsureCapacity(num + 1);
		}
		if (m_ActiveFlags[num])
		{
			throw new InvalidOperationException($"[IdAllocator] Duplicate ID detected during Allocate: {num}.");
		}
		m_ActiveFlags[num] = true;
		m_ActiveCount++;
		return num;
	}

	public void Release(int id)
	{
		if (id < 0 || id >= m_NextId)
		{
			throw new ArgumentOutOfRangeException("id", $"[IdAllocator] Cannot release ID out of range: {id}.");
		}
		if (!m_ActiveFlags[id])
		{
			throw new InvalidOperationException($"[IdAllocator] Attempted to release an ID that is not active: {id}.");
		}
		m_ActiveFlags[id] = false;
		m_ActiveCount--;
		m_PendingIds.Add(id);
	}

	public void FlushPendingIds()
	{
		if (m_PendingIds.Count > 0)
		{
			for (int i = 0; i < m_PendingIds.Count; i++)
			{
				m_FreeIds.Push(m_PendingIds.get_Item(i));
			}
			m_PendingIds.Clear();
		}
	}

	public void Reset()
	{
		m_NextId = 0;
		m_ActiveCount = 0;
		m_FreeIds.Clear();
		m_PendingIds.Clear();
		Array.Clear(m_ActiveFlags, 0, m_ActiveFlags.Length);
	}

	private void EnsureCapacity(int required)
	{
		if (m_ActiveFlags.Length < required)
		{
			bool[] array = new bool[Math.Max(m_ActiveFlags.Length * 2, required)];
			Array.Copy(m_ActiveFlags, array, m_ActiveFlags.Length);
			m_ActiveFlags = array;
		}
	}
}
