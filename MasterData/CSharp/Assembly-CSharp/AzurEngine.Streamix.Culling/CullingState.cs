using System;
using AzurEngine.Streamix.Render;
using AzurEngine.Streamix.Utils;
using TaggedAlloc;
using Unity.Collections;

namespace AzurEngine.Streamix.Culling;

public class CullingState : IDisposable
{
	public EShaderPassType passType;

	public NativeList<bool> curVisibility;

	public NativeList<bool> lastVisibility;

	public NativeList<int> newEntries;

	public NativeList<int> deleteEntries;

	private int m_EntryCapacity;

	private bool m_IsDisposed;

	public CullingState(EShaderPassType passType, int capacity)
	{
		this.passType = passType;
		newEntries = NativeTagFactory.CreateList<int>(capacity, Allocator.Persistent, NativeTagId.StreamixCulling);
		deleteEntries = NativeTagFactory.CreateList<int>(capacity, Allocator.Persistent, NativeTagId.StreamixCulling);
		curVisibility = NativeTools.CreateList<bool>(capacity, NativeTagId.StreamixCulling);
		lastVisibility = NativeTools.CreateList<bool>(capacity, NativeTagId.StreamixCulling);
		m_EntryCapacity = capacity;
	}

	public void EnsureEntryCapacity(int capacity)
	{
		if (capacity > m_EntryCapacity)
		{
			curVisibility.Clear();
			curVisibility.Resize(capacity, NativeArrayOptions.ClearMemory);
			lastVisibility.Resize(capacity, NativeArrayOptions.ClearMemory);
			newEntries.SetCapacity(capacity);
			deleteEntries.SetCapacity(capacity);
			m_EntryCapacity = capacity;
		}
	}

	public void Swap()
	{
		NativeList<bool> nativeList = lastVisibility;
		NativeList<bool> nativeList2 = curVisibility;
		curVisibility = nativeList;
		lastVisibility = nativeList2;
		NativeTools.Clear(curVisibility.AsArray(), 1);
	}

	public void Clear()
	{
		if (!m_IsDisposed)
		{
			NativeTools.Clear(curVisibility.AsArray(), 1);
			NativeTools.Clear(lastVisibility.AsArray(), 1);
			newEntries.Clear();
			deleteEntries.Clear();
		}
	}

	public void Dispose()
	{
		if (!m_IsDisposed)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref curVisibility);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref lastVisibility);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref newEntries);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref deleteEntries);
			m_EntryCapacity = 0;
			m_IsDisposed = true;
		}
	}
}
