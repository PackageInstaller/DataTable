using System;
using System.Collections.Generic;
using AzurEngine.Streamix.Core;
using AzurEngine.Streamix.Utils;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace AzurEngine.Streamix.Culling;

public class FlatCullingSystem : IDisposable
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("CullingSystem");

	public const int maxNewEntryPerFrame = 20000;

	public bool EnableJob = true;

	private readonly InstanceHub m_Hub;

	private readonly FlatEntryStore m_Store;

	private readonly List<SceneViewport> m_SceneViewports = new List<SceneViewport>();

	private readonly Dictionary<int, NativeList<bool>> m_VisibleDataMap = new Dictionary<int, NativeList<bool>>();

	private readonly int m_WorldSize = 4096;

	private Vector3 m_WorldCenter;

	private JobHandle m_JobHandle;

	private bool m_IsDisposed;

	public int ViewportCount => m_SceneViewports.Count;

	public FlatEntryStore GetStore()
	{
		return m_Store;
	}

	public FlatCullingSystem(InstanceHub instanceHub)
	{
		m_Hub = instanceHub;
		m_WorldCenter = Vector3.zero;
		m_Store = new FlatEntryStore(instanceHub);
		sLog.Info("[FlatCullingSystem] Created. Expected containers: 3 (Store) + 1 (NewEntryPerFrame) = 4 so far");
	}

	public void RegisterViewport(SceneViewport viewport)
	{
		viewport.id = m_SceneViewports.Count;
		m_SceneViewports.Add(viewport);
		m_VisibleDataMap.set_Item(viewport.id, NativeTools.CreateList<bool>(m_Hub.EntryCapacity, NativeTagId.StreamixCulling));
		sLog.Info($"[FlatCullingSystem] Registered viewport {viewport.id}. Total viewports: {m_SceneViewports.Count}. Added 7 containers for VisibleData.");
	}

	public int NewEntry(Bounds _)
	{
		return m_Store.Insert();
	}

	public void RemoveEntry(int entryId)
	{
		m_Store.Remove(entryId);
	}

	public void UpdateWorldCenter(in Vector3 worldCenter)
	{
		m_WorldCenter = worldCenter;
	}

	private void EnsureEntryCapacity(int requiredCapacity)
	{
		foreach (SceneViewport sceneViewport in m_SceneViewports)
		{
			NativeList<bool> value = m_VisibleDataMap.get_Item(sceneViewport.id);
			if (value.Length < requiredCapacity)
			{
				value.Clear();
				value.Resize(requiredCapacity, NativeArrayOptions.ClearMemory);
			}
			m_VisibleDataMap.set_Item(sceneViewport.id, value);
		}
	}

	public void Update(NativeArray<Bounds> EntryBoundsArr)
	{
		m_JobHandle.Complete();
		m_JobHandle = default;
		if (m_Store.ActiveCount <= 0)
		{
			return;
		}
		EnsureEntryCapacity(m_Hub.EntryCapacity);
		foreach (SceneViewport sceneViewport in m_SceneViewports)
		{
			NativeList<bool> nativeList = m_VisibleDataMap.get_Item(sceneViewport.id);
			if (EnableJob)
			{
				JobHandle job = IJobParallelForExtensions.Schedule(new FlatFrustumQueryJob
				{
					frustum = sceneViewport.frustum,
					entries = EntryBoundsArr,
					entryInUse = m_Store.EntryInUse,
					visibility = nativeList.AsArray()
				}, m_Store.MaxEntryId + 1, 64);
				m_JobHandle = JobHandle.CombineDependencies(m_JobHandle, job);
			}
			else
			{
				FlatFrustumQueryJob.Fallback(sceneViewport.frustum, EntryBoundsArr, m_Store.EntryInUse, nativeList.AsArray());
			}
		}
	}

	public void Complete()
	{
		m_JobHandle.Complete();
	}

	public NativeArray<bool> GetVisibility(int viewportId)
	{
		if (m_VisibleDataMap.TryGetValue(viewportId, out var value))
		{
			return value.AsArray();
		}
		return default;
	}

	public void FlushIdAllocator()
	{
		m_Store.FlushIdAllocator();
	}

	public void Clear()
	{
		if (m_IsDisposed)
		{
			return;
		}
		m_JobHandle.Complete();
		sLog.Info("[FlatCullingSystem] ActiveCount : {0} Clearing...", m_Store.ActiveCount);
		m_WorldCenter = Vector3.zero;
		m_Store.Clear();
		foreach (int key in m_VisibleDataMap.Keys)
		{
			NativeTools.Clear(m_VisibleDataMap.get_Item(key).AsArray(), 1);
		}
	}

	public void Dispose()
	{
		if (m_IsDisposed)
		{
			return;
		}
		sLog.Info("[FlatCullingSystem] ActiveCount : {0} Disposing...", m_Store.ActiveCount);
		m_JobHandle.Complete();
		foreach (KeyValuePair<int, NativeList<bool>> item in m_VisibleDataMap)
		{
			NativeList<bool> list = item.Value;
			NativeTaggedDisposeExtensions.DisposeWithStat(ref list);
		}
		m_VisibleDataMap.Clear();
		m_SceneViewports.Clear();
		m_Store.Dispose();
		m_IsDisposed = true;
	}
}
