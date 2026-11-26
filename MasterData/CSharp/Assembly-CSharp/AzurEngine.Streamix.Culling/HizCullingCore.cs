using System;
using AzurEngine.Streamix.Utils;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace AzurEngine.Streamix.Culling;

public class HizCullingCore : IDisposable
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("HizCullingCore");

	private HizCulling2 m_CullingDynamic;

	private ComputeShader m_ComputeShader;

	private NativeList<Bounds> m_AABBs;

	private NativeList<bool> m_VisibleResults;

	private Action<CommandBuffer> m_Dispatch;

	private Action<NativeArray<bool>, JobHandle> m_CullingCallback;

	private JobHandle m_JobHandle;

	private int m_Capacity;

	private bool m_IsDisposed;

	public NativeArray<Bounds> AABBs => m_AABBs.AsArray();

	public HizCullingCore(int capacity)
	{
		m_ComputeShader = Resources.Load("HizCullingCompute") as ComputeShader;
		m_CullingCallback = HizCullingCallBack;
		m_CullingDynamic = new HizCulling2(capacity, m_ComputeShader);
		m_CullingDynamic.SetCullingCallback(m_CullingCallback);
		m_Dispatch = (CommandBuffer cmd) =>
		{
			m_CullingDynamic?.Execute(cmd);
		};
		m_AABBs = NativeTools.CreateList<Bounds>(capacity, NativeTagId.StreamixCulling);
		m_VisibleResults = NativeTools.CreateList<bool>(capacity, NativeTagId.StreamixCulling);
		m_Capacity = capacity;
	}

	private void HizCullingCallBack(NativeArray<bool> results, JobHandle handle)
	{
		m_JobHandle.Complete();
		if (!m_IsDisposed && results.IsCreated && m_AABBs.IsCreated && m_VisibleResults.IsCreated)
		{
			UpdateVisibleResultsJob jobData = new UpdateVisibleResultsJob
			{
				callbackResults = results,
				aabbs = m_AABBs.AsArray(),
				visibleResults = m_VisibleResults.AsArray()
			};
			m_JobHandle = IJobParallelForExtensions.Schedule(jobData, m_VisibleResults.Length, 128, handle);
		}
	}

	public NativeArray<bool> CompleteCullingAndGetResults()
	{
		m_JobHandle.Complete();
		return m_VisibleResults.AsArray();
	}

	private void EnsureEntryCapacity(int capacity)
	{
		if (capacity > m_Capacity)
		{
			sLog.Info("Resize HizCullingCore {0} -> {1}", m_Capacity, capacity);
			m_JobHandle.Complete();
			m_CullingDynamic?.Dipose();
			m_CullingDynamic = new HizCulling2(capacity, m_ComputeShader);
			m_CullingDynamic.SetCullingCallback(m_CullingCallback);
			m_Dispatch = (CommandBuffer cmd) =>
			{
				m_CullingDynamic?.Execute(cmd);
			};
			m_AABBs.Clear();
			m_AABBs.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_VisibleResults.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_Capacity = capacity;
		}
	}

	public void DispatchOnly(NativeArray<Bounds> entries, NativeArray<bool> entryInUse)
	{
		if (entries.IsCreated && entries.Length != 0)
		{
			int length = entries.Length;
			EnsureEntryCapacity(length);
			IJobParallelForExtensions.Schedule(new UpdateAABBsJob
			{
				entries = entries,
				entryInUse = entryInUse,
				AABBs = m_AABBs.AsArray(),
				entryLength = length
			}, m_Capacity, 128, m_JobHandle).Complete();
			m_CullingDynamic.SetCullingEntityAABBs(m_AABBs.AsArray());
			HizComputePass.RegisterDispatch(m_Dispatch);
		}
	}

	public void Complete()
	{
		m_JobHandle.Complete();
	}

	public void Clear()
	{
		if (!m_IsDisposed)
		{
			m_JobHandle.Complete();
			NativeTools.Clear(m_VisibleResults.AsArray(), 1);
		}
	}

	public void Dispose()
	{
		if (!m_IsDisposed)
		{
			m_IsDisposed = true;
			m_JobHandle.Complete();
			m_CullingDynamic?.Dipose();
			m_CullingDynamic = null;
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_AABBs);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_VisibleResults);
			m_Capacity = 0;
			sLog.Info("Disposed HizCullingCore");
		}
	}
}
