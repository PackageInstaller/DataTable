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

		public ResourceWaiter(List<ResourceEntry> _1, bool _1, Action<bool> _1)
		{
			m_success = _1;
			m_onCompleted = _1;
			for (int i = 0; i < _1.Count; i++)
			{
				m_pendingKeys.Add(_1.get_Item(i).Request.Key);
			}
		}

		public void Complete(string _1, bool _1)
		{
			if (m_pendingKeys.Remove(_1))
			{
				m_success &= _1;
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

	public void Prefetch(BattleResourcePlan _1)
	{
		if (_1 == null || _1.RequestVersion <= 0 || (m_prefetchedPlanVersions.TryGetValue(_1.BatchId, out var value) && value == _1.RequestVersion))
		{
			return;
		}
		m_prefetchedPlanVersions.set_Item(_1.BatchId, _1.RequestVersion);
		ResourceLoadTask resourceLoadTask = new ResourceLoadTask();
		resourceLoadTask.Generation = m_generation;
		resourceLoadTask.Plan = _1;
		int num = 0;
		for (int i = 0; i < _1.Requests.Count; i++)
		{
			BattleResourceRequest battleResourceRequest = _1.Requests.get_Item(i);
			m_declaredPaths.Add(battleResourceRequest.Path);
			if (m_entries.TryGetValue(battleResourceRequest.Key, out var value2))
			{
				value2.Plan = _1;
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
				value2 = CreateEntry(battleResourceRequest, _1, (cachedResource == null) ? BattleResourceState.Loading : BattleResourceState.Ready);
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
		Debug.Log($"[BattleResourcePlan] batch={_1.BatchId} process={_1.ProcessName} skill={_1.SkillId} actor={_1.ActorId} total={_1.Requests.Count} blocking={_1.BlockingCount} optional={_1.OptionalCount} warmup={_1.WarmupCount} cacheHit={resourceLoadTask.CacheHitCount} inflightHit={resourceLoadTask.InflightHitCount} failed={num}");
		if (resourceLoadTask.Entries.Count > 0)
		{
			m_loadTasks.Enqueue(resourceLoadTask);
			StartPendingLoadTasks();
		}
	}

	public int WaitForBlocking(BattleResourcePlan _1, Action<bool> _1)
	{
		if (_1 == null)
		{
			_1?.Invoke(obj: true);
			return 0;
		}
		Prefetch(_1);
		List<ResourceEntry> list = new List<ResourceEntry>();
		bool flag = true;
		for (int i = 0; i < _1.Requests.Count; i++)
		{
			BattleResourceRequest battleResourceRequest = _1.Requests.get_Item(i);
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
			_1?.Invoke(flag);
			return 0;
		}
		ResourceWaiter item = new ResourceWaiter(list, flag, _1);
		for (int j = 0; j < list.Count; j++)
		{
			list.get_Item(j).Waiters.Add(item);
		}
		return list.Count;
	}

	public bool HasPendingBlocking(BattleResourcePlan _1)
	{
		if (_1 == null)
		{
			return false;
		}
		for (int i = 0; i < _1.Requests.Count; i++)
		{
			BattleResourceRequest battleResourceRequest = _1.Requests.get_Item(i);
			if (battleResourceRequest.Priority == BattleResourcePriority.Blocking && (!m_entries.TryGetValue(battleResourceRequest.Key, out var value) || value.State != BattleResourceState.Ready))
			{
				return true;
			}
		}
		return false;
	}

	public bool TryGetResource<T>(string _1, out T _1) where T : UnityEngine.Object
	{
		return Singleton<BattleResourceCache>.Instance.TryGet<T>(_1, out _1);
	}

	public void RegisterSyncResource(string _1, UnityEngine.Object _1)
	{
		if (string.IsNullOrEmpty(_1) || _1 == null)
		{
			return;
		}
		Singleton<BattleResourceCache>.Instance.Add(_1, _1);
		if (!m_pathEntries.TryGetValue(_1, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			ResourceEntry resourceEntry = value.get_Item(i);
			if (resourceEntry.Request.AssetType.IsInstanceOfType(_1))
			{
				resourceEntry.State = BattleResourceState.Ready;
				NotifyEntry(resourceEntry, _1: true);
			}
		}
	}

	public void LogSyncFallback(string _1, string _1)
	{
		if (!string.IsNullOrEmpty(_1) && m_pathEntries.TryGetValue(_1, out var value) && value.Count > 0)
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

	private ResourceEntry CreateEntry(BattleResourceRequest _1, BattleResourcePlan _1, BattleResourceState _1)
	{
		ResourceEntry resourceEntry = new ResourceEntry();
		resourceEntry.Request = _1;
		resourceEntry.Plan = _1;
		resourceEntry.State = _1;
		m_entries.Add(_1.Key, resourceEntry);
		if (!m_pathEntries.TryGetValue(_1.Path, out var value))
		{
			value = new List<ResourceEntry>();
			m_pathEntries.Add(_1.Path, value);
		}
		value.Add(resourceEntry);
		return resourceEntry;
	}

	private UnityEngine.Object GetCachedResource(BattleResourceRequest _1)
	{
		UnityEngine.Object _2 = MonoSingleton<CharacterResourceManager>.Instance.GetResource<UnityEngine.Object>(_1.Path);
		if (_2 != null && _1.AssetType.IsInstanceOfType(_2))
		{
			return _2;
		}
		if (Singleton<BattleResourceCache>.Instance.Contains(_1.Path, _1.AssetType))
		{
			Singleton<BattleResourceCache>.Instance.TryGet<UnityEngine.Object>(_1.Path, out _2);
			return _2;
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
				}, _1: true);
			}
			catch (Exception ex)
			{
				Debug.LogErrorFormat("[BattleResourceReady] batch={0} startException={1}", loadTask.Plan.BatchId, ex);
				OnLoadTaskCompleted(loadTask);
			}
		}
	}

	private void OnLoadTaskCompleted(ResourceLoadTask _1)
	{
		if (_1.Generation != m_generation)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < _1.Entries.Count; i++)
		{
			ResourceEntry resourceEntry = _1.Entries.get_Item(i);
			bool flag = _1.Results.TryGetValue(resourceEntry.Request.Path, out var value) && value != null && resourceEntry.Request.AssetType.IsInstanceOfType(value);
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
				Debug.LogWarningFormat("[BattleResourceFailed] batch={0} path={1} type={2} source={3}", _1.Plan.BatchId, resourceEntry.Request.Path, resourceEntry.Request.AssetType.Name, (resourceEntry.Request.Sources.Count > 0) ? resourceEntry.Request.Sources.get_Item(0) : string.Empty);
			}
			NotifyEntry(resourceEntry, flag);
		}
		if (Singleton<BattleResourceCache>.Instance.Count > m_peakCacheCount)
		{
			m_peakCacheCount = Singleton<BattleResourceCache>.Instance.Count;
		}
		float num3 = (Time.realtimeSinceStartup - _1.StartTime) * 1000f;
		Debug.Log($"[BattleResourceReady] batch={_1.Plan.BatchId} cacheHit={_1.CacheHitCount} inflightHit={_1.InflightHitCount} loaded={num} failed={num2} loadMs={num3:F1} cacheCount={Singleton<BattleResourceCache>.Instance.Count}");
		m_activeLoadTaskCount--;
		StartPendingLoadTasks();
	}

	private void NotifyEntry(ResourceEntry _1, bool _1)
	{
		for (int i = 0; i < _1.Waiters.Count; i++)
		{
			_1.Waiters.get_Item(i).Complete(_1.Request.Key, _1);
		}
		_1.Waiters.Clear();
	}
}
