using System;
using System.Collections.Generic;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Utils;
using UnityEngine;

namespace AzurEngine.Streamix.Core;

public class InstanceManager
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("InstanceManager");

	private readonly IdAllocator m_IdAllocator;

	private readonly InstanceHub m_Hub;

	private InstanceData[] m_Instances;

	private int[] m_Generations;

	private DirtyFlags[] m_DirtyFlagsArr;

	private int[] m_EntryIdToInstId;

	private int m_MaxInstanceId = -1;

	public List<int> DirtyInstances;

	private int m_InstanceCapacity;

	private int m_EntryCapacity;

	private bool m_IsDisposed;

	public DirtyFlags[] DirtyFlagsArr => m_DirtyFlagsArr;

	public int AllocatedSlots => m_MaxInstanceId + 1;

	public int ActiveCount => m_IdAllocator.ActiveCount;

	public int DirtyTransformCount { get; private set; }

	public int InstanceCapacity => m_InstanceCapacity;

	public int EntryCapacity => m_EntryCapacity;

	public bool IsSlotAlive(int idx)
	{
		if (idx >= 0 && idx <= m_MaxInstanceId && m_Instances[idx] != null)
		{
			return m_Instances[idx].IsAlive;
		}
		return false;
	}

	public InstanceManager(InstanceHub instanceHub)
	{
		m_Hub = instanceHub;
		m_InstanceCapacity = m_Hub.InstanceCapacity;
		PoolClassBase<InstanceData>.Warmup(m_InstanceCapacity);
		DirtyInstances = new List<int>(m_InstanceCapacity);
		m_IdAllocator = new IdAllocator(m_InstanceCapacity);
		m_Instances = new InstanceData[m_InstanceCapacity];
		m_Generations = new int[m_InstanceCapacity];
		m_DirtyFlagsArr = new DirtyFlags[m_InstanceCapacity];
		m_EntryCapacity = m_Hub.EntryCapacity;
		m_EntryIdToInstId = new int[m_EntryCapacity];
		Array.Fill(m_EntryIdToInstId, -1);
		DirtyTransformCount = 0;
	}

	private void EnsureInstanceCapacity(int capacity)
	{
		if (capacity > m_InstanceCapacity)
		{
			Array.Resize(ref m_Instances, capacity);
			Array.Resize(ref m_Generations, capacity);
			Array.Resize(ref m_DirtyFlagsArr, capacity);
			m_InstanceCapacity = capacity;
		}
	}

	private void EnsureEntryCapacity(int capacity)
	{
		if (capacity > m_EntryCapacity)
		{
			int[] entryIdToInstId = m_EntryIdToInstId;
			m_EntryIdToInstId = new int[capacity];
			Array.Fill(m_EntryIdToInstId, -1);
			Array.Copy(entryIdToInstId, m_EntryIdToInstId, entryIdToInstId.Length);
			m_EntryCapacity = capacity;
		}
	}

	public InstanceHandle Allocate(int archetypeId, int proxyIndex, string name = null)
	{
		int num = m_IdAllocator.Allocate();
		m_MaxInstanceId = Math.Max(m_MaxInstanceId, num);
		m_Hub.EnsureInstanceCapacity(m_MaxInstanceId + 1);
		EnsureInstanceCapacity(m_Hub.InstanceCapacity);
		InstanceData instanceData = PoolClassBase<InstanceData>.Get();
		instanceData.Init(num, proxyIndex, archetypeId, name);
		m_DirtyFlagsArr[num] = DirtyFlags.None;
		m_Instances[num] = instanceData;
		m_Generations[num]++;
		return new InstanceHandle(num, proxyIndex, m_Generations[num]);
	}

	public void Free(in InstanceHandle handle)
	{
		if (Validate(in handle))
		{
			int index = handle.Index;
			PoolClassBase<InstanceData>.Release(m_Instances[index]);
			m_Instances[index] = null;
			m_DirtyFlagsArr[index] = DirtyFlags.None;
			m_Generations[index]++;
			m_IdAllocator.Release(index);
		}
	}

	public bool Validate(in InstanceHandle handle)
	{
		if (handle.Index >= 0 && handle.Index <= m_MaxInstanceId && m_Instances[handle.Index] != null)
		{
			return m_Generations[handle.Index] == handle.Generation;
		}
		return false;
	}

	internal bool TryGetGeneration(int index, out int generation)
	{
		if (index < 0 || index > m_MaxInstanceId || m_Generations == null || index >= m_Generations.Length)
		{
			generation = 0;
			return false;
		}
		generation = m_Generations[index];
		return true;
	}

	public bool TryGetInstanceData(in InstanceHandle handle, out InstanceData instanceData)
	{
		if (!Validate(in handle))
		{
			instanceData = null;
			return false;
		}
		instanceData = m_Instances[handle.Index];
		return true;
	}

	public List<InstanceHandle> GetArchetypeInstances(int archetypeId)
	{
		List<InstanceHandle> list = new List<InstanceHandle>();
		for (int i = 0; i <= m_MaxInstanceId; i++)
		{
			if (m_Instances[i] != null && m_Instances[i].ArchetypeId == archetypeId)
			{
				list.Add(new InstanceHandle(i, m_Instances[i].ProxyIndex, m_Generations[i]));
			}
		}
		return list;
	}

	public bool TryGetInstanceDataByIndex(int idx, out InstanceData instanceData)
	{
		instanceData = ((idx >= 0 && idx <= m_MaxInstanceId) ? m_Instances[idx] : null);
		return instanceData != null;
	}

	internal bool SetFloat(in InstanceHandle handle, int propertyId, float value)
	{
		if (!TryGetInstanceData(in handle, out var instanceData))
		{
			sLog.Error("SetFloat Invalid handle (Index={0}, Gen={1})", handle.Index, handle.Generation);
			return false;
		}
		instanceData.GetOrCreateProperties().SetFloat(propertyId, in value);
		MarkDirtyInternal(instanceData.Index, DirtyFlags.Properties);
		return true;
	}

	internal bool SetVector(in InstanceHandle handle, int propertyId, in Vector4 value)
	{
		if (!TryGetInstanceData(in handle, out var instanceData))
		{
			sLog.Error("SetVector Invalid handle (Index={0}, Gen={1})", handle.Index, handle.Generation);
			return false;
		}
		instanceData.GetOrCreateProperties().SetVector(propertyId, in value);
		MarkDirtyInternal(instanceData.Index, DirtyFlags.Properties);
		return true;
	}

	internal bool SetKeyword(in InstanceHandle handle, string keyword, bool value)
	{
		if (!TryGetInstanceData(in handle, out var instanceData))
		{
			sLog.Error("SetKeyword Invalid handle (Index={0}, Gen={1})", handle.Index, handle.Generation);
			return false;
		}
		instanceData.GetOrCreateProperties().SetKeyword(keyword, in value);
		MarkDirtyInternal(instanceData.Index, DirtyFlags.Keywords);
		return true;
	}

	internal bool SetShaderOverride(in InstanceHandle handle, ShaderOverrideHandle setHandle)
	{
		if (!TryGetInstanceData(in handle, out var instanceData))
		{
			sLog.Error("SetShaderOverride Invalid handle (Index={0}, Gen={1})", handle.Index, handle.Generation);
			return false;
		}
		instanceData.SetShaderOverride(setHandle);
		MarkDirtyInternal(instanceData.Index, DirtyFlags.Shader);
		return true;
	}

	public DirtyFlags GetDirtyFlags(int idx)
	{
		if (idx < 0 || idx > m_MaxInstanceId)
		{
			return DirtyFlags.None;
		}
		return m_DirtyFlagsArr[idx];
	}

	private void MarkDirtyInternal(int idx, DirtyFlags flag)
	{
		if ((flag & ~DirtyFlags.Transform) != 0 && (m_DirtyFlagsArr[idx] & ~DirtyFlags.Transform) == 0)
		{
			DirtyInstances.Add(idx);
		}
		if ((flag & DirtyFlags.Transform) != 0 && (m_DirtyFlagsArr[idx] & DirtyFlags.Transform) == 0)
		{
			DirtyTransformCount++;
		}
		m_DirtyFlagsArr[idx] |= flag;
	}

	public void MarkDirty(int idx, in DirtyFlags flag)
	{
		if (IsSlotAlive(idx))
		{
			MarkDirtyInternal(idx, flag);
		}
	}

	public void ClearDirtyFlags()
	{
		if (DirtyInstances.Count > 0 || DirtyTransformCount > 0)
		{
			Array.Fill(m_DirtyFlagsArr, DirtyFlags.None);
			DirtyInstances.Clear();
			DirtyTransformCount = 0;
		}
	}

	public int GetInstanceByEntry(int entryId)
	{
		if (entryId < 0 || entryId >= m_EntryIdToInstId.Length)
		{
			return -1;
		}
		return m_EntryIdToInstId[entryId];
	}

	public void UnmapEntry(int entryId)
	{
		if (entryId >= 0 && entryId < m_EntryIdToInstId.Length)
		{
			m_EntryIdToInstId[entryId] = -1;
		}
	}

	public void MapEntry(int entryId, int instanceIndex)
	{
		if (entryId < 0 || instanceIndex < 0)
		{
			sLog.Error("MapEntry: entryId {0} or instanceIndex {1} invalid", entryId, instanceIndex);
			return;
		}
		m_Hub.EnsureEntryCapacity(entryId + 1);
		EnsureEntryCapacity(m_Hub.EntryCapacity);
		if (m_EntryIdToInstId[entryId] != -1)
		{
			sLog.Warn("MapEntry: entryId {0} already mapped to instance {1}, overwriting with {2}", entryId, m_EntryIdToInstId[entryId], instanceIndex);
		}
		m_EntryIdToInstId[entryId] = instanceIndex;
	}

	public void FlushIdAllocator()
	{
		m_IdAllocator.FlushPendingIds();
	}

	internal long EstimateMemoryBytes()
	{
		return 0 + ManagedArrayBytes(m_Instances, IntPtr.Size) + ManagedArrayBytes(m_Generations, 4) + ManagedArrayBytes(m_DirtyFlagsArr, 1) + ManagedArrayBytes(m_EntryIdToInstId, 4) + (long)(DirtyInstances?.Capacity ?? 0) * 4L;
	}

	private static long ManagedArrayBytes(Array array, int elementSize)
	{
		if (array != null)
		{
			return (long)array.Length * (long)elementSize;
		}
		return 0L;
	}

	public void Clear()
	{
		if (m_IsDisposed)
		{
			return;
		}
		sLog.Info("[InstanceManager] Clearing..., m_MaxInstanceId = {0}, ActiveCount = {1}", m_MaxInstanceId, m_IdAllocator.ActiveCount);
		if (m_Instances != null)
		{
			for (int i = 0; i < m_Instances.Length; i++)
			{
				if (m_Instances[i] != null)
				{
					PoolClassBase<InstanceData>.Release(m_Instances[i]);
					m_Generations[i]++;
				}
				m_Instances[i] = null;
			}
		}
		if (m_DirtyFlagsArr != null)
		{
			Array.Fill(m_DirtyFlagsArr, DirtyFlags.None);
		}
		DirtyInstances.Clear();
		DirtyTransformCount = 0;
		if (m_EntryIdToInstId != null)
		{
			Array.Fill(m_EntryIdToInstId, -1);
		}
		m_MaxInstanceId = -1;
		m_IdAllocator.Reset();
	}

	public void Dispose()
	{
		if (!m_IsDisposed)
		{
			sLog.Info("[InstanceManager] Disposing...");
			m_Instances = null;
			m_Generations = null;
			m_DirtyFlagsArr = null;
			m_EntryIdToInstId = null;
			m_MaxInstanceId = -1;
			m_IdAllocator.Reset();
			DirtyInstances.Clear();
			DirtyTransformCount = 0;
			m_IsDisposed = true;
		}
	}

	internal IdAllocatorStats GetIdAllocatorStats()
	{
		return m_IdAllocator.GetStats();
	}
}
