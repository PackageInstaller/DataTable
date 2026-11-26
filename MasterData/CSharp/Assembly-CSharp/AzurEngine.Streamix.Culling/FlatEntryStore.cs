using System;
using AzurEngine.Streamix.Core;
using AzurEngine.Streamix.Utils;
using TaggedAlloc;
using Unity.Collections;

namespace AzurEngine.Streamix.Culling;

public class FlatEntryStore : IDisposable
{
	private readonly InstanceHub m_Hub;

	private readonly IdAllocator m_IdAllocator;

	private int m_MaxEntryId;

	private NativeList<bool> m_EntryInUse;

	private NativeList<bool> m_LastEntryInUse;

	private int m_EntryCapacity;

	private bool m_IsDisposed;

	public NativeArray<bool> EntryInUse => m_EntryInUse.AsArray();

	public NativeArray<bool> LastEntryInUse => m_LastEntryInUse.AsArray();

	public int MaxEntryId => m_MaxEntryId;

	public int ActiveCount { get; private set; }

	public FlatEntryStore(InstanceHub instanceHub)
	{
		m_Hub = instanceHub;
		m_MaxEntryId = -1;
		ActiveCount = 0;
		m_EntryCapacity = m_Hub.EntryCapacity;
		m_EntryInUse = NativeTools.CreateList<bool>(m_EntryCapacity, NativeTagId.StreamixCulling);
		m_LastEntryInUse = NativeTools.CreateList<bool>(m_EntryCapacity, NativeTagId.StreamixCulling);
		m_IdAllocator = new IdAllocator(m_EntryCapacity);
	}

	private void EnsureEntryCapacity(int capacity)
	{
		if (capacity > m_EntryCapacity)
		{
			m_EntryInUse.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_LastEntryInUse.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_EntryCapacity = capacity;
		}
	}

	public int Insert()
	{
		int num = m_IdAllocator.Allocate();
		m_MaxEntryId = Math.Max(m_MaxEntryId, num);
		m_Hub.EnsureEntryCapacity(num + 1);
		EnsureEntryCapacity(m_Hub.EntryCapacity);
		m_LastEntryInUse.set_Item(num, false);
		m_EntryInUse.set_Item(num, true);
		ActiveCount++;
		return num;
	}

	public bool Remove(int entryId)
	{
		if (entryId < 0 || entryId >= m_EntryCapacity || !m_EntryInUse.get_Item(entryId))
		{
			return false;
		}
		m_LastEntryInUse.set_Item(entryId, false);
		m_EntryInUse.set_Item(entryId, false);
		m_IdAllocator.Release(entryId);
		ActiveCount--;
		return true;
	}

	public void SnapshotEntryInUse()
	{
		if (m_MaxEntryId >= 0 && m_EntryInUse.IsCreated && m_LastEntryInUse.IsCreated)
		{
			int length = Math.Min(m_MaxEntryId + 1, Math.Min(m_EntryInUse.Length, m_LastEntryInUse.Length));
			NativeArray<bool>.Copy(m_EntryInUse.AsArray(), 0, m_LastEntryInUse.AsArray(), 0, length);
		}
	}

	public void FlushIdAllocator()
	{
		m_IdAllocator.FlushPendingIds();
	}

	internal IdAllocatorStats GetIdAllocatorStats()
	{
		return m_IdAllocator.GetStats();
	}

	public void Clear()
	{
		if (!m_IsDisposed)
		{
			m_MaxEntryId = -1;
			m_IdAllocator.Reset();
			if (ActiveCount > 0)
			{
				NativeTools.Clear(m_EntryInUse.AsArray(), 1);
				NativeTools.Clear(m_LastEntryInUse.AsArray(), 1);
			}
			ActiveCount = 0;
		}
	}

	public void Dispose()
	{
		if (!m_IsDisposed)
		{
			m_MaxEntryId = -1;
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_EntryInUse);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_LastEntryInUse);
			m_IsDisposed = true;
		}
	}
}
