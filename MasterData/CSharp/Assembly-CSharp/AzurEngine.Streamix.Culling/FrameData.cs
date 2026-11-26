using System;
using AzurEngine.Streamix.Utils;
using TaggedAlloc;
using Unity.Collections;

namespace AzurEngine.Streamix.Culling;

public class FrameData : IDisposable
{
	public NativeList<bool> Results;

	public HizCullingCore CullingCore;

	public bool HasSubmits;

	public bool HasResults;

	private int m_Capacity;

	private bool m_IsDisposed;

	public FrameData(int capacity)
	{
		Results = NativeTools.CreateList<bool>(capacity, NativeTagId.StreamixCulling);
		CullingCore = new HizCullingCore(capacity);
		HasSubmits = false;
		HasResults = false;
		m_IsDisposed = false;
		m_Capacity = capacity;
	}

	public void EnsureEntryCapacity(int capacity)
	{
		if (capacity > m_Capacity)
		{
			Results.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_Capacity = capacity;
		}
	}

	public void Clear()
	{
		if (!m_IsDisposed)
		{
			NativeTools.Clear(Results.AsArray(), 1);
			CullingCore.Clear();
			HasSubmits = false;
			HasResults = false;
		}
	}

	public void Dispose()
	{
		if (!m_IsDisposed)
		{
			CullingCore.Dispose();
			NativeTaggedDisposeExtensions.DisposeWithStat(ref Results);
			m_IsDisposed = true;
		}
	}
}
