using AzurEngine.Streamix.Core;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace AzurEngine.Streamix.Culling;

public class HizCullingSystem
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("HizCullingSystem");

	private readonly InstanceHub m_Hub;

	private const int FrameBufferCount = 3;

	private readonly FrameData[] m_FrameBuffer = new FrameData[3];

	private int m_FrameIndex;

	private int m_FrameCount;

	private bool m_IsDisposed;

	public bool Enabled = true;

	private readonly bool m_SupportComputeShaders;

	private bool m_Support;

	public bool DebugDrawEnabled;

	public HizCullingSystem(InstanceHub hub)
	{
		m_Hub = hub;
		for (int i = 0; i < 3; i++)
		{
			m_FrameBuffer[i] = new FrameData(m_Hub.EntryCapacity);
		}
		m_FrameIndex = 0;
		m_FrameCount = 0;
		m_SupportComputeShaders = SystemInfo.supportsComputeShaders;
	}

	public void CheckSupport()
	{
		if (!m_IsDisposed)
		{
			bool flag = m_SupportComputeShaders && HizFeature.Enable;
			if (flag != m_Support)
			{
				m_Support = flag;
				sLog.Info("HizCullingSystem m_Support changed to {0}", m_Support);
			}
		}
	}

	public void Update(NativeArray<Bounds> entryBoundsArr, NativeArray<bool> entryInUse)
	{
		CheckSupport();
		if (!Enabled || !m_Support)
		{
			return;
		}
		FrameData frameData = m_FrameBuffer[m_FrameIndex];
		if (frameData == null)
		{
			sLog.Error("writeFrameData is null at index {0}", m_FrameIndex);
			return;
		}
		if (m_FrameCount >= 3 && frameData.HasSubmits)
		{
			NativeArray<bool> src = frameData.CullingCore.CompleteCullingAndGetResults();
			frameData.EnsureEntryCapacity(m_Hub.EntryCapacity);
			NativeArray<bool>.Copy(src, frameData.Results.AsArray(), src.Length);
			frameData.HasResults = true;
		}
		frameData.CullingCore.DispatchOnly(entryBoundsArr, entryInUse);
		CollectDebugDrawAABB(frameData.CullingCore.AABBs);
		frameData.HasSubmits = true;
		m_FrameIndex = (m_FrameIndex + 1) % 3;
		m_FrameCount++;
	}

	public bool GetCullResults(out NativeArray<bool> cullResults)
	{
		if (!Enabled || !m_Support)
		{
			cullResults = default;
			return false;
		}
		FrameData frameData = m_FrameBuffer[m_FrameIndex];
		if (frameData == null)
		{
			sLog.Error("readFrameData is null at index {0}", m_FrameIndex);
			cullResults = default;
			return false;
		}
		if (m_FrameCount < 3 || !frameData.HasResults)
		{
			cullResults = default;
			return false;
		}
		frameData.EnsureEntryCapacity(m_Hub.EntryCapacity);
		cullResults = frameData.Results.AsArray();
		CollectDebugDrawResults(in cullResults);
		return true;
	}

	public void Complete()
	{
		if (!m_IsDisposed)
		{
			for (int i = 0; i < 3; i++)
			{
				m_FrameBuffer[i]?.CullingCore.Complete();
			}
		}
	}

	public void Clear()
	{
		if (m_IsDisposed)
		{
			return;
		}
		if (m_FrameBuffer != null)
		{
			for (int i = 0; i < 3; i++)
			{
				m_FrameBuffer[i]?.Clear();
			}
		}
		m_FrameCount = 0;
		m_FrameIndex = 0;
		ClearDebugDrawData();
	}

	public void Dispose()
	{
		if (m_IsDisposed)
		{
			return;
		}
		if (m_FrameBuffer != null)
		{
			for (int i = 0; i < 3; i++)
			{
				m_FrameBuffer[i]?.Dispose();
				m_FrameBuffer[i] = null;
			}
		}
		m_FrameCount = 0;
		m_FrameIndex = 0;
		ClearDebugDrawData();
		m_IsDisposed = true;
	}

	private void CollectDebugDrawAABB(in NativeArray<Bounds> aabb)
	{
	}

	private void CollectDebugDrawResults(in NativeArray<bool> results)
	{
	}

	public void DrawHizDebugAABBs()
	{
	}

	private void ClearDebugDrawData()
	{
	}
}
