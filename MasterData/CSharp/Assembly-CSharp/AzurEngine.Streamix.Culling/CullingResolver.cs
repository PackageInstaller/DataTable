using System.Collections.Generic;
using AzurEngine.Streamix.Core;
using AzurEngine.Streamix.Render;
using Unity.Collections;
using Unity.Jobs;

namespace AzurEngine.Streamix.Culling;

public class CullingResolver
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("CullingResolver");

	private InstanceHub m_Hub;

	private readonly Dictionary<int, CullingState> m_States = new Dictionary<int, CullingState>();

	private JobHandle m_JobHandle;

	public CullingResolver(InstanceHub instanceHub)
	{
		m_Hub = instanceHub;
	}

	public void Prepare()
	{
		m_JobHandle.Complete();
		m_JobHandle = default;
	}

	public void RegisterViewport(int viewportId, EShaderPassType passType)
	{
		if (m_States.TryGetValue(viewportId, out var value) && value != null)
		{
			value.passType = passType;
			value.EnsureEntryCapacity(m_Hub.EntryCapacity);
			value.Clear();
		}
		else
		{
			value = new CullingState(passType, m_Hub.EntryCapacity);
			m_States.set_Item(viewportId, value);
		}
	}

	public void ResolveViewport(int viewportId, int maxEntryId, NativeArray<bool> EntryInUse, NativeArray<bool> LastEntryInUse, NativeArray<bool> flatVisibility, NativeArray<bool> hizVisibility, bool hasHizResults, bool cullingEnabled = true)
	{
		if (!m_States.TryGetValue(viewportId, out var value))
		{
			sLog.Error("ResolveViewport: viewportId {0} not found", viewportId);
			return;
		}
		if (value == null || m_Hub == null)
		{
			sLog.Error("ResolveViewport: invalid data");
			sLog.Error("state: {0}", value);
			sLog.Error("instanceManager: {0}", m_Hub);
			return;
		}
		value.EnsureEntryCapacity(m_Hub.EntryCapacity);
		value.newEntries.Clear();
		value.deleteEntries.Clear();
		if (!cullingEnabled)
		{
			JobHandle job = IJobParallelForExtensions.Schedule(new ResolveVisibilityBypassJob
			{
				curEntryInUse = EntryInUse,
				lastEntryInUse = LastEntryInUse,
				lastVisibility = value.lastVisibility.AsArray(),
				curVisibility = value.curVisibility.AsArray(),
				newEntries = value.newEntries.AsParallelWriter(),
				deleteEntries = value.deleteEntries.AsParallelWriter()
			}, maxEntryId + 1, 128);
			m_JobHandle = JobHandle.CombineDependencies(job, m_JobHandle);
		}
		else if (hasHizResults && hizVisibility.IsCreated)
		{
			JobHandle job2 = IJobParallelForExtensions.Schedule(new ResolveVisibilityWithHizJob
			{
				flatVisibility = flatVisibility,
				hizVisibility = hizVisibility,
				curEntryInUse = EntryInUse,
				lastEntryInUse = LastEntryInUse,
				lastVisibility = value.lastVisibility.AsArray(),
				curVisibility = value.curVisibility.AsArray(),
				newEntries = value.newEntries.AsParallelWriter(),
				deleteEntries = value.deleteEntries.AsParallelWriter()
			}, maxEntryId + 1, 128);
			m_JobHandle = JobHandle.CombineDependencies(job2, m_JobHandle);
		}
		else
		{
			JobHandle job3 = IJobParallelForExtensions.Schedule(new ResolveVisibilityJob
			{
				flatVisibility = flatVisibility,
				curEntryInUse = EntryInUse,
				lastEntryInUse = LastEntryInUse,
				lastVisibility = value.lastVisibility.AsArray(),
				curVisibility = value.curVisibility.AsArray(),
				newEntries = value.newEntries.AsParallelWriter(),
				deleteEntries = value.deleteEntries.AsParallelWriter()
			}, maxEntryId + 1, 128);
			m_JobHandle = JobHandle.CombineDependencies(job3, m_JobHandle);
		}
	}

	public void Complete()
	{
		m_JobHandle.Complete();
		foreach (CullingState value in m_States.Values)
		{
			value?.Swap();
		}
	}

	public bool GetEntryUpdateResult(int viewportId, out NativeList<int> newEntries, out NativeList<int> deleteEntries)
	{
		if (!m_States.TryGetValue(viewportId, out var value))
		{
			sLog.Error("GetEntryUpdateResult: viewportId {0} not found", viewportId);
			newEntries = default;
			deleteEntries = default;
			return false;
		}
		newEntries = value.newEntries;
		deleteEntries = value.deleteEntries;
		return true;
	}

	public NativeArray<bool> GetEntryVisibility(int viewportId)
	{
		if (!m_States.TryGetValue(viewportId, out var value))
		{
			sLog.Error("GetEntryVisibility: viewportId {0} not found", viewportId);
			return default;
		}
		return value.lastVisibility.AsArray();
	}

	public bool TryGetEntryVisibility(int viewportId, int entryId, out bool visible)
	{
		visible = false;
		if (entryId < 0)
		{
			return false;
		}
		if (!m_States.TryGetValue(viewportId, out var value) || value == null)
		{
			return false;
		}
		NativeArray<bool> nativeArray = value.lastVisibility.AsArray();
		if (!nativeArray.IsCreated || entryId >= nativeArray.Length)
		{
			return false;
		}
		visible = nativeArray.get_Item(entryId);
		return true;
	}

	public void Clear()
	{
		foreach (CullingState value in m_States.Values)
		{
			value?.Clear();
		}
	}

	public void Dispose()
	{
		foreach (CullingState value in m_States.Values)
		{
			value?.Dispose();
		}
		m_States.Clear();
	}
}
