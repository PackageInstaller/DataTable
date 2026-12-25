using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public sealed class BattleResourceScheduler : Singleton<BattleResourceScheduler>
{
	private sealed class ResourceEntry
	{
		public BattleResourceRequest Request;

		public BattleResourceState State;

		public BattleResourcePlan Plan;

		public readonly List<ResourceWaiter> Waiters = new List<ResourceWaiter>();
	}

	private sealed class ResourceLoadTask
	{
		public int Generation;

		public BattleResourcePlan Plan;

		public readonly List<ResourceEntry> Entries = new List<ResourceEntry>();

		public readonly HashSet<string> Paths = new HashSet<string>();

		public readonly Dictionary<string, UnityEngine.Object> Results = new Dictionary<string, UnityEngine.Object>();

		public float StartTime;

		public int CacheHitCount;

		public int InflightHitCount;
	}

	private sealed class ResourceWaiter
	{
		private readonly HashSet<string> m_pendingKeys = new HashSet<string>();

		private Action<bool> m_onCompleted;

		private bool m_success;

		public ResourceWaiter(List<ResourceEntry> p1, bool p2, Action<bool> p3)
		{
			m_success = p2;
			m_onCompleted = p3;
			for (int i = 0; i < p1.Count; i++)
			{
				m_pendingKeys.Add(p1.get_Item(i).Request.Key);
			}
		}

		public void Complete(string p1, bool p2)
		{
			if (m_pendingKeys.Remove(p1))
			{
				m_success &= p2;
				if (m_pendingKeys.Count == 0 && m_onCompleted != null)
				{
					Action<bool> onCompleted = m_onCompleted;
					m_onCompleted = null;
					onCompleted(m_success);
				}
			}
		}
	}

	private const int MaxConcurrentLoadTaskCount = 2;

	private readonly Dictionary<string, ResourceEntry> m_entries = new Dictionary<string, ResourceEntry>();

	private readonly Dictionary<string, List<ResourceEntry>> m_pathEntries = new Dictionary<string, List<ResourceEntry>>();

	private readonly Dictionary<int, int> m_prefetchedPlanVersions = new Dictionary<int, int>();

	private readonly HashSet<string> m_declaredPaths = new HashSet<string>();

	private readonly Queue<ResourceLoadTask> m_loadTasks = new Queue<ResourceLoadTask>();

	private int m_generation = 1;

	private int m_activeLoadTaskCount;

	private int m_peakCacheCount;

	public void Prefetch(BattleResourcePlan p1)
	{
		if (p1 == null || p1.RequestVersion <= 0 || (m_prefetchedPlanVersions.TryGetValue(p1.BatchId, out var value) && value == p1.RequestVersion))
		{
			return;
		}
		m_prefetchedPlanVersions.set_Item(p1.BatchId, p1.RequestVersion);
		ResourceLoadTask resourceLoadTask = new ResourceLoadTask();
		resourceLoadTask.Generation = m_generation;
		resourceLoadTask.Plan = p1;
		int num = 0;
		for (int i = 0; i < p1.Requests.Count; i++)
		{
			BattleResourceRequest battleResourceRequest = p1.Requests.get_Item(i);
			m_declaredPaths.Add(battleResourceRequest.Path);
			if (m_entries.TryGetValue(battleResourceRequest.Key, out var value2))
			{
				value2.Plan = p1;
				if (value2.State == BattleResourceState.Ready)
				{
					resourceLoadTask.CacheHitCount++;
				}
				else if (value2.State == BattleResourceState.Loading)
				{
					resourceLoadTask.InflightHitCount++;
				}
				else if (value2.State == BattleResourceState.Failed)
				{
					num++;
				}
			}
			else
			{
				UnityEngine.Object cachedResource = GetCachedResource(battleResourceRequest);
				value2 = CreateEntry(battleResourceRequest, p1, (cachedResource == null) ? BattleResourceState.Loading : BattleResourceState.Ready);
				if (cachedResource != null)
				{
					Singleton<BattleResourceCache>.Instance.Add(battleResourceRequest.Path, cachedResource);
					resourceLoadTask.CacheHitCount++;
				}
				else
				{
					resourceLoadTask.Entries.Add(value2);
					resourceLoadTask.Paths.Add(battleResourceRequest.Path);
				}
			}
		}
		Debug.Log($"[BattleResourcePlan] batch={p1.BatchId} process={p1.ProcessName} skill={p1.SkillId} actor={p1.ActorId} total={p1.Requests.Count} blocking={p1.BlockingCount} optional={p1.OptionalCount} warmup={p1.WarmupCount} cacheHit={resourceLoadTask.CacheHitCount} inflightHit={resourceLoadTask.InflightHitCount} failed={num}");
		if (resourceLoadTask.Entries.Count > 0)
		{
			m_loadTasks.Enqueue(resourceLoadTask);
			StartPendingLoadTasks();
		}
	}

	public int WaitForBlocking(BattleResourcePlan p1, Action<bool> p2)
	{
		if (p1 == null)
		{
			p2?.Invoke(obj: true);
			return 0;
		}
		Prefetch(p1);
		List<ResourceEntry> list = new List<ResourceEntry>();
		bool flag = true;
		for (int i = 0; i < p1.Requests.Count; i++)
		{
			BattleResourceRequest battleResourceRequest = p1.Requests.get_Item(i);
			if (battleResourceRequest.Priority == BattleResourcePriority.Blocking)
			{
				if (!m_entries.TryGetValue(battleResourceRequest.Key, out var value) || value.State == BattleResourceState.Failed)
				{
					flag = false;
				}
				else if (value.State == BattleResourceState.Loading)
				{
					list.Add(value);
				}
			}
		}
		if (list.Count == 0)
		{
			p2?.Invoke(flag);
			return 0;
		}
		ResourceWaiter item = new ResourceWaiter(list, flag, p2);
		for (int j = 0; j < list.Count; j++)
		{
			list.get_Item(j).Waiters.Add(item);
		}
		return list.Count;
	}

	public bool HasPendingBlocking(BattleResourcePlan p1)
	{
		if (p1 == null)
		{
			return false;
		}
		for (int i = 0; i < p1.Requests.Count; i++)
		{
			BattleResourceRequest battleResourceRequest = p1.Requests.get_Item(i);
			if (battleResourceRequest.Priority == BattleResourcePriority.Blocking && (!m_entries.TryGetValue(battleResourceRequest.Key, out var value) || value.State != BattleResourceState.Ready))
			{
				return true;
			}
		}
		return false;
	}

	public bool TryGetResource<T>(string p1, out T p2) where T : UnityEngine.Object
	{
		return Singleton<BattleResourceCache>.Instance.TryGet<T>(p1, out p2);
	}

	public void RegisterSyncResource(string p1, UnityEngine.Object p2)
	{
		if (string.IsNullOrEmpty(p1) || p2 == null)
		{
			return;
		}
		Singleton<BattleResourceCache>.Instance.Add(p1, p2);
		if (!m_pathEntries.TryGetValue(p1, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			ResourceEntry resourceEntry = value.get_Item(i);
			if (resourceEntry.Request.AssetType.IsInstanceOfType(p2))
			{
				resourceEntry.State = BattleResourceState.Ready;
				NotifyEntry(resourceEntry, p2: true);
			}
		}
	}

	public void LogSyncFallback(string p1, string p2)
	{
		if (!string.IsNullOrEmpty(p1) && m_pathEntries.TryGetValue(p1, out var value) && value.Count > 0)
		{
			_ = value.get_Item(0).Plan;
			_ = value.get_Item(0).State;
		}
	}

	public void Clear()
	{
		Debug.Log("[BattleResourceClear] generation={0} cacheCount={1} peakCacheCount={2} loadingTask={3} queuedTask={4}", m_generation, Singleton<BattleResourceCache>.Instance.Count, m_peakCacheCount, m_activeLoadTaskCount, m_loadTasks.Count);
		m_generation++;
		m_activeLoadTaskCount = 0;
		m_peakCacheCount = 0;
		m_entries.Clear();
		m_pathEntries.Clear();
		m_prefetchedPlanVersions.Clear();
		m_declaredPaths.Clear();
		m_loadTasks.Clear();
		Singleton<BattleResourceCache>.Instance.Clear();
	}

	private ResourceEntry CreateEntry(BattleResourceRequest p1, BattleResourcePlan p2, BattleResourceState p3)
	{
		ResourceEntry resourceEntry = new ResourceEntry();
		resourceEntry.Request = p1;
		resourceEntry.Plan = p2;
		resourceEntry.State = p3;
		m_entries.Add(p1.Key, resourceEntry);
		if (!m_pathEntries.TryGetValue(p1.Path, out var value))
		{
			value = new List<ResourceEntry>();
			m_pathEntries.Add(p1.Path, value);
		}
		value.Add(resourceEntry);
		return resourceEntry;
	}

	private UnityEngine.Object GetCachedResource(BattleResourceRequest p1)
	{
		UnityEngine.Object p2 = MonoSingleton<CharacterResourceManager>.Instance.GetResource<UnityEngine.Object>(p1.Path);
		if (p2 != null && p1.AssetType.IsInstanceOfType(p2))
		{
			return p2;
		}
		if (Singleton<BattleResourceCache>.Instance.Contains(p1.Path, p1.AssetType))
		{
			Singleton<BattleResourceCache>.Instance.TryGet<UnityEngine.Object>(p1.Path, out p2);
			return p2;
		}
		return null;
	}

	private void StartPendingLoadTasks()
	{
		while (m_activeLoadTaskCount < 2 && m_loadTasks.Count > 0)
		{
			ResourceLoadTask loadTask = m_loadTasks.Dequeue();
			if (loadTask.Generation != m_generation)
			{
				continue;
			}
			m_activeLoadTaskCount++;
			loadTask.StartTime = Time.realtimeSinceStartup;
			try
			{
				ResourceManager.Instance.StartLoadAssetsCorutineEx(loadTask.Paths, loadTask.Results, () =>
				{
					OnLoadTaskCompleted(loadTask);
				}, p4: true);
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("[BattleResourceReady] batch={0} startException={1}", loadTask.Plan.BatchId, ex);
				OnLoadTaskCompleted(loadTask);
			}
		}
	}

	private void OnLoadTaskCompleted(ResourceLoadTask p1)
	{
		if (p1.Generation != m_generation)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < p1.Entries.Count; i++)
		{
			ResourceEntry resourceEntry = p1.Entries.get_Item(i);
			bool flag = p1.Results.TryGetValue(resourceEntry.Request.Path, out var value) && value != null && resourceEntry.Request.AssetType.IsInstanceOfType(value);
			if (!flag && Singleton<BattleResourceCache>.Instance.Contains(resourceEntry.Request.Path, resourceEntry.Request.AssetType))
			{
				Singleton<BattleResourceCache>.Instance.TryGet<UnityEngine.Object>(resourceEntry.Request.Path, out value);
				flag = value != null;
			}
			if (flag)
			{
				Singleton<BattleResourceCache>.Instance.Add(resourceEntry.Request.Path, value);
				resourceEntry.State = BattleResourceState.Ready;
				num++;
			}
			else
			{
				resourceEntry.State = BattleResourceState.Failed;
				num2++;
				Debug.LogWarningFormat("[BattleResourceFailed] batch={0} path={1} type={2} source={3}", p1.Plan.BatchId, resourceEntry.Request.Path, resourceEntry.Request.AssetType.Name, (resourceEntry.Request.Sources.Count > 0) ? resourceEntry.Request.Sources.get_Item(0) : string.Empty);
			}
			NotifyEntry(resourceEntry, flag);
		}
		if (Singleton<BattleResourceCache>.Instance.Count > m_peakCacheCount)
		{
			m_peakCacheCount = Singleton<BattleResourceCache>.Instance.Count;
		}
		float num3 = (Time.realtimeSinceStartup - p1.StartTime) * 1000f;
		Debug.Log($"[BattleResourceReady] batch={p1.Plan.BatchId} cacheHit={p1.CacheHitCount} inflightHit={p1.InflightHitCount} loaded={num} failed={num2} loadMs={num3:F1} cacheCount={Singleton<BattleResourceCache>.Instance.Count}");
		m_activeLoadTaskCount--;
		StartPendingLoadTasks();
	}

	private void NotifyEntry(ResourceEntry p1, bool p2)
	{
		for (int i = 0; i < p1.Waiters.Count; i++)
		{
			p1.Waiters.get_Item(i).Complete(p1.Request.Key, p2);
		}
		p1.Waiters.Clear();
	}
}
