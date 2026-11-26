using System;
using System.Collections.Generic;
using AzurEngine.Streamix.Culling;
using AzurEngine.Streamix.Lod;
using AzurEngine.Streamix.Utils;
using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace AzurEngine.Streamix.Core;

public class TransformProcessor : IDisposable
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("TransformProcessor");

	private readonly InstanceHub m_Hub;

	private NativeList<TransformData> m_TransformDataArr;

	private NativeList<int> m_ArchetypeArr;

	private NativeList<Bounds> m_LocalBoundsArr;

	private NativeList<Matrix4x4> m_MatrixArr;

	private NativeList<Bounds> m_WorldBoundsArr;

	private NativeList<bool> m_DataDirtyArr;

	private NativeList<bool> m_DataValidArr;

	private NativeList<int> m_InstIdToEntryId;

	private NativeList<Bounds> m_EntryBoundsArr;

	private readonly HashSet<int> m_RegistInstances;

	private readonly HashSet<int> m_UpdateInstances;

	private unsafe TransformData* m_TransformDataPtr = null;

	private unsafe bool* m_DataDirtyPtr = null;

	private JobHandle m_JobHandle;

	private int m_InstanceCapacity;

	private int m_EntryCapacity;

	private int m_ArchetypeCapacity;

	public bool EnableJob = true;

	private bool m_NeedUpdate;

	private bool m_IsDisposed;

	public NativeArray<Matrix4x4> MatrixArr => m_MatrixArr.AsArray();

	public NativeArray<Bounds> EntryBoundsArr => m_EntryBoundsArr.AsArray();

	public unsafe TransformProcessor(InstanceHub instanceHub)
	{
		m_Hub = instanceHub;
		m_InstanceCapacity = m_Hub.InstanceCapacity;
		m_RegistInstances = new HashSet<int>(m_InstanceCapacity);
		m_UpdateInstances = new HashSet<int>(m_InstanceCapacity);
		m_ArchetypeArr = NativeTools.CreateList<int>(m_InstanceCapacity, NativeTagId.StreamixTransform);
		m_TransformDataArr = NativeTools.CreateList<TransformData>(m_InstanceCapacity, NativeTagId.StreamixTransform);
		m_MatrixArr = NativeTools.CreateList<Matrix4x4>(m_InstanceCapacity, NativeTagId.StreamixTransform);
		m_WorldBoundsArr = NativeTools.CreateList<Bounds>(m_InstanceCapacity, NativeTagId.StreamixTransform);
		m_DataDirtyArr = NativeTools.CreateList<bool>(m_InstanceCapacity, NativeTagId.StreamixTransform);
		m_DataValidArr = NativeTools.CreateList<bool>(m_InstanceCapacity, NativeTagId.StreamixTransform);
		m_InstIdToEntryId = NativeTools.CreateList<int>(m_InstanceCapacity, NativeTagId.StreamixTransform);
		NativeTools.FillWithMinusOne(m_InstIdToEntryId.AsArray());
		m_EntryCapacity = m_Hub.EntryCapacity;
		m_EntryBoundsArr = NativeTools.CreateList<Bounds>(m_EntryCapacity, NativeTagId.StreamixTransform);
		m_ArchetypeCapacity = 16;
		m_LocalBoundsArr = NativeTools.CreateList<Bounds>(m_ArchetypeCapacity, NativeTagId.StreamixTransform);
		m_TransformDataPtr = m_TransformDataArr.GetUnsafePtr();
		m_DataDirtyPtr = m_DataDirtyArr.GetUnsafePtr();
	}

	private unsafe void EnsureInstanceCapacity(int capacity)
	{
		if (capacity > m_InstanceCapacity)
		{
			m_TransformDataArr.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_ArchetypeArr.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_LocalBoundsArr.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_MatrixArr.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_WorldBoundsArr.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_DataDirtyArr.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_DataValidArr.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_InstIdToEntryId.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_InstanceCapacity = capacity;
			m_TransformDataPtr = m_TransformDataArr.GetUnsafePtr();
			m_DataDirtyPtr = m_DataDirtyArr.GetUnsafePtr();
		}
	}

	private void EnsureEntryCapacity(int capacity)
	{
		if (capacity > m_EntryCapacity)
		{
			m_EntryBoundsArr.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_EntryCapacity = capacity;
		}
	}

	private void EnsureArchetypeCapacity(int capacity)
	{
		if (capacity > m_ArchetypeCapacity)
		{
			m_LocalBoundsArr.Resize(capacity, NativeArrayOptions.ClearMemory);
			m_ArchetypeCapacity = capacity;
		}
	}

	public void RegisterArchetype(int archetypeIdx, in Bounds localBounds)
	{
		EnsureArchetypeCapacity(archetypeIdx + 1);
		m_LocalBoundsArr.set_Item(archetypeIdx, localBounds);
	}

	public void UnregisterArchetype(int archetypeIdx)
	{
		if (archetypeIdx >= 0 && archetypeIdx < m_ArchetypeCapacity)
		{
			m_LocalBoundsArr.set_Item(archetypeIdx, default(Bounds));
		}
	}

	public void RegisterInstance(in int archetypeIdx, int instanceIdx, in TransformData transformData)
	{
		m_Hub.EnsureInstanceCapacity(instanceIdx + 1);
		EnsureInstanceCapacity(m_Hub.InstanceCapacity);
		m_TransformDataArr.set_Item(instanceIdx, transformData);
		m_ArchetypeArr.set_Item(instanceIdx, archetypeIdx);
		m_DataDirtyArr.set_Item(instanceIdx, true);
		m_DataValidArr.set_Item(instanceIdx, true);
		m_InstIdToEntryId.set_Item(instanceIdx, -1);
		m_RegistInstances.Add(instanceIdx);
		if (!EnableJob)
		{
			m_UpdateInstances.Add(instanceIdx);
		}
		m_NeedUpdate = true;
	}

	public unsafe void SetTransform(int instanceIdx, in TransformData transformData)
	{
		if (instanceIdx >= 0 && instanceIdx < m_InstanceCapacity)
		{
			if (m_TransformDataPtr != null)
			{
				m_TransformDataPtr[instanceIdx] = transformData;
			}
			else
			{
				m_TransformDataArr.set_Item(instanceIdx, transformData);
			}
			if (m_DataDirtyPtr != null)
			{
				m_DataDirtyPtr[instanceIdx] = true;
			}
			else
			{
				m_DataDirtyArr.set_Item(instanceIdx, true);
			}
			m_NeedUpdate = true;
			if (!EnableJob)
			{
				m_UpdateInstances.Add(instanceIdx);
			}
		}
	}

	public void UnregisterInstance(int instanceIdx)
	{
		if (instanceIdx < 0 || instanceIdx >= m_InstanceCapacity)
		{
			return;
		}
		if (!EnableJob)
		{
			m_UpdateInstances.Remove(instanceIdx);
			m_MatrixArr.set_Item(instanceIdx, Matrix4x4.identity);
			m_WorldBoundsArr.set_Item(instanceIdx, default(Bounds));
			int num = m_InstIdToEntryId.get_Item(instanceIdx);
			if (num >= 0 && num < m_EntryBoundsArr.Length)
			{
				m_EntryBoundsArr.set_Item(num, default(Bounds));
			}
		}
		m_RegistInstances.Remove(instanceIdx);
		m_DataDirtyArr.set_Item(instanceIdx, true);
		m_DataValidArr.set_Item(instanceIdx, false);
		m_InstIdToEntryId.set_Item(instanceIdx, -1);
		m_ArchetypeArr.set_Item(instanceIdx, -1);
	}

	public void Execute(int allocatedSlots)
	{
		if (m_NeedUpdate)
		{
			if (EnableJob)
			{
				TransformComputeJob jobData = new TransformComputeJob
				{
					dataDirtyArr = m_DataDirtyArr.AsArray(),
					dataValidArr = m_DataValidArr.AsArray(),
					transformDataArr = m_TransformDataArr.AsArray(),
					archetypeArr = m_ArchetypeArr.AsArray(),
					localBoundsArr = m_LocalBoundsArr.AsArray(),
					outMatrices = m_MatrixArr.AsArray(),
					outWorldBounds = m_WorldBoundsArr.AsArray(),
					instIdToEntryId = m_InstIdToEntryId.AsArray(),
					outEntryBounds = m_EntryBoundsArr.AsArray()
				};
				m_JobHandle = IJobParallelForExtensions.Schedule(jobData, allocatedSlots, 64);
				m_JobHandle.Complete();
			}
			else
			{
				TransformComputeJob.Fallback(m_UpdateInstances, m_TransformDataArr.AsArray(), m_ArchetypeArr.AsArray(), m_MatrixArr.AsArray(), m_LocalBoundsArr.AsArray(), m_WorldBoundsArr.AsArray(), m_InstIdToEntryId.AsArray(), m_EntryBoundsArr.AsArray());
			}
			m_NeedUpdate = false;
		}
	}

	public void ProcessPendingRegistrations(InstanceManager instMgr, FlatCullingSystem cullingSystem, LodEvaluator lodEvaluator)
	{
		foreach (int registInstance in m_RegistInstances)
		{
			if (!instMgr.TryGetInstanceDataByIndex(registInstance, out var instanceData))
			{
				continue;
			}
			Bounds bounds = m_WorldBoundsArr.get_Item(registInstance);
			int num = cullingSystem.NewEntry(bounds);
			m_Hub.EnsureEntryCapacity(num + 1);
			EnsureEntryCapacity(m_Hub.EntryCapacity);
			if (num >= 0 && num < m_EntryBoundsArr.Length)
			{
				instanceData.SetEntryId(num);
				instMgr.MapEntry(num, registInstance);
				MapEntry(num, registInstance);
				if (instanceData.MultiLods)
				{
					lodEvaluator.TrackEntry(num);
				}
				m_EntryBoundsArr.set_Item(num, bounds);
			}
			else
			{
				sLog.Warn("[ProcessPendingRegistrations] Failed to allocate entry for instance {0} Archetype {1} Bounds {2}, set should not draw", instanceData.Index, instanceData.ArchetypeId, bounds.ToString());
				instanceData.SetShouldDraw(shouldDraw: false);
			}
		}
		m_RegistInstances.Clear();
	}

	public void GetMatrix(int instanceIdx, out Matrix4x4 matrix)
	{
		matrix = ((instanceIdx >= 0 && instanceIdx < m_InstanceCapacity) ? m_MatrixArr.get_Item(instanceIdx) : Matrix4x4.identity);
	}

	internal bool TryGetTransformData(int instanceIdx, out TransformData data)
	{
		if (instanceIdx >= 0 && instanceIdx < m_InstanceCapacity && m_TransformDataArr.IsCreated)
		{
			data = m_TransformDataArr.get_Item(instanceIdx);
			return true;
		}
		data = default;
		return false;
	}

	internal bool TryGetWorldBounds(int instanceIdx, out Bounds bounds)
	{
		if (instanceIdx >= 0 && instanceIdx < m_InstanceCapacity && m_WorldBoundsArr.IsCreated)
		{
			bounds = m_WorldBoundsArr.get_Item(instanceIdx);
			return true;
		}
		bounds = default;
		return false;
	}

	public void UnmapEntry(int instanceIndex)
	{
		if (instanceIndex >= 0 && instanceIndex < m_InstanceCapacity)
		{
			m_InstIdToEntryId.set_Item(instanceIndex, -1);
		}
	}

	public void MapEntry(int entryId, int instanceIndex)
	{
		if (entryId < 0 || instanceIndex < 0)
		{
			sLog.Error("MapEntry: entryId {0} or instanceIndex {1} invalid", entryId, instanceIndex);
			return;
		}
		m_Hub.EnsureInstanceCapacity(instanceIndex + 1);
		EnsureInstanceCapacity(m_Hub.InstanceCapacity);
		if (m_InstIdToEntryId.get_Item(instanceIndex) != -1)
		{
			sLog.Warn("MapEntry: instanceIndex {0} already mapped to entry {1}, overwriting with {2}", instanceIndex, m_InstIdToEntryId.get_Item(instanceIndex), entryId);
		}
		m_InstIdToEntryId.set_Item(instanceIndex, entryId);
	}

	public void Complete()
	{
		m_JobHandle.Complete();
	}

	private static long NativeListBytes<T>(NativeList<T> list) where T : unmanaged
	{
		if (!list.IsCreated)
		{
			return 0L;
		}
		return (long)list.Capacity * (long)UnsafeUtility.SizeOf<T>();
	}

	internal long EstimateMemoryBytes()
	{
		return 0 + NativeListBytes(m_TransformDataArr) + NativeListBytes(m_ArchetypeArr) + NativeListBytes(m_LocalBoundsArr) + NativeListBytes(m_MatrixArr) + NativeListBytes(m_WorldBoundsArr) + NativeListBytes(m_DataDirtyArr) + NativeListBytes(m_DataValidArr) + NativeListBytes(m_InstIdToEntryId) + NativeListBytes(m_EntryBoundsArr);
	}

	public void Clear()
	{
		if (!m_IsDisposed)
		{
			sLog.Info("[TransformProcessor] Clearing...");
			m_JobHandle.Complete();
			m_RegistInstances.Clear();
			m_UpdateInstances.Clear();
			NativeTools.Clear(m_DataDirtyArr.AsArray(), 1);
			NativeTools.Clear(m_DataValidArr.AsArray(), 1);
			NativeTools.FillWithMinusOne(m_InstIdToEntryId.AsArray());
			m_NeedUpdate = false;
		}
	}

	public unsafe void Dispose()
	{
		if (!m_IsDisposed)
		{
			sLog.Info("[TransformProcessor] Disposing...");
			m_RegistInstances.Clear();
			m_UpdateInstances.Clear();
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_TransformDataArr);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_ArchetypeArr);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_MatrixArr);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_WorldBoundsArr);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_DataDirtyArr);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_DataValidArr);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_InstIdToEntryId);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_EntryBoundsArr);
			NativeTaggedDisposeExtensions.DisposeWithStat(ref m_LocalBoundsArr);
			m_TransformDataPtr = null;
			m_DataDirtyPtr = null;
			m_IsDisposed = true;
		}
	}
}
