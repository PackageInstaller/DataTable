using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class FSMManager : Singleton<FSMManager>
{
	public delegate AssetOperation DGLoadAssetAsync(string path, Action<UnityEngine.Object, AssetOperation> obj, ExternalManager.ELoadMode mode, LoadPriority priority = LoadPriority.Low);

	private class FsmConfigData
	{
		public List<int> marks = new List<int>();

		public NewFsmConfig config;

		public float time;

		public AssetOperation handle;

		public string path;

		public Dictionary<int, EventListHandler> OnStoreEnd = new Dictionary<int, EventListHandler>();

		public PreloadComponent.EStoreStatus Status;

		public void Clear()
		{
			marks.Clear();
			config = null;
			time = 0f;
			path = string.Empty;
			handle.Dispose();
			OnStoreEnd.Clear();
			Status = PreloadComponent.EStoreStatus.None;
		}
	}

	public DGLoadAssetAsync loadHandler;

	private Dictionary<long, FsmConfigData> m_dic = new Dictionary<long, FsmConfigData>();

	private List<long> m_waitDelete = new List<long>();

	public override void LateUpdate()
	{
		using (new ProfilerScopeName("FSMManager::LateUpdate"))
		{
			m_waitDelete.Clear();
			foreach (KeyValuePair<long, FsmConfigData> item in m_dic)
			{
				if (item.Value.marks.Count <= 0 && (Macro.isLoadingSceneClearPool || Time.time - item.Value.time > ResStrategyMgr.battleConfig.fsmConfigClearTime))
				{
					m_waitDelete.Add(item.Key);
				}
			}
			for (int i = 0; i < m_waitDelete.Count; i++)
			{
				long key = m_waitDelete.get_Item(i);
				m_dic.get_Item(key).handle.Dispose();
				m_dic.Remove(key);
			}
		}
	}

	public void ManualGC()
	{
		bool isLoadingSceneClearPool = Macro.isLoadingSceneClearPool;
		Macro.isLoadingSceneClearPool = true;
		Singleton<FSMManager>.p_instance?.Update();
		Singleton<FSMManager>.p_instance?.LateUpdate();
		Macro.isLoadingSceneClearPool = isLoadingSceneClearPool;
	}

	public static bool IsStored(int id)
	{
		return Singleton<FSMManager>.p_instance.m_dic.ContainsKey(id);
	}

	public static void Store(int markIndex, Dictionary<long, string> pathDic, Action onStoreOver, bool isSync = false, LoadPriority priority = LoadPriority.Low)
	{
		if (pathDic.Count <= 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		int count = pathDic.Count;
		Action action = () =>
		{
			count--;
			if (count <= 0)
			{
				onStoreOver?.Invoke();
			}
		};
		foreach (KeyValuePair<long, string> item in pathDic)
		{
			if (!Singleton<FSMManager>.p_instance.m_dic.ContainsKey(item.Key))
			{
				FsmConfigData fsmConfigData = new FsmConfigData();
				fsmConfigData.config = null;
				fsmConfigData.path = item.Value;
				fsmConfigData.Status = PreloadComponent.EStoreStatus.None;
				Singleton<FSMManager>.p_instance.m_dic.Add(item.Key, fsmConfigData);
			}
			MarkReference(item.Key, markIndex);
			PreloadComponent.EStoreStatus status = Singleton<FSMManager>.p_instance.m_dic.get_Item(item.Key).Status;
			if (status == PreloadComponent.EStoreStatus.Success || status == PreloadComponent.EStoreStatus.Failed)
			{
				action();
				continue;
			}
			Singleton<FSMManager>.p_instance.m_dic.get_Item(item.Key).OnStoreEnd.TryAdd(markIndex, new EventListHandler());
			Singleton<FSMManager>.p_instance.m_dic.get_Item(item.Key).OnStoreEnd.get_Item(markIndex).Add(action);
			if (status == PreloadComponent.EStoreStatus.Loading && Singleton<FSMManager>.p_instance.m_dic.get_Item(item.Key).handle.IsValid)
			{
				_ = Singleton<FSMManager>.p_instance.m_dic.get_Item(item.Key).marks.Count;
				continue;
			}
			Singleton<FSMManager>.p_instance.m_dic.get_Item(item.Key).Status = ((Singleton<FSMManager>.p_instance.loadHandler != null) ? PreloadComponent.EStoreStatus.Loading : PreloadComponent.EStoreStatus.Failed);
			Singleton<FSMManager>.p_instance.m_dic.get_Item(item.Key).handle = StoreOne(item.Key, item.Value, (isSync || Macro.isForceSyncLoadAsset) ? ExternalManager.ELoadMode.Sync : ExternalManager.ELoadMode.Async, priority);
		}
	}

	private static AssetOperation StoreOne(long pathHash, string path, ExternalManager.ELoadMode loadMode, LoadPriority priority = LoadPriority.Low)
	{
		if (Singleton<FSMManager>.p_instance.loadHandler == null)
		{
			return default;
		}
		return Singleton<FSMManager>.p_instance.loadHandler(path, (UnityEngine.Object o, AssetOperation h) =>
		{
			Singleton<FSMManager>.p_instance.m_dic.get_Item(pathHash).Status = ((o == null) ? PreloadComponent.EStoreStatus.Failed : PreloadComponent.EStoreStatus.Success);
			if (!(o == null))
			{
				NewFsmConfig newFsmConfig = o as NewFsmConfig;
				if (newFsmConfig != null)
				{
					Singleton<FSMManager>.p_instance.m_dic.get_Item(pathHash).config = newFsmConfig;
				}
			}
			foreach (EventListHandler value in Singleton<FSMManager>.p_instance.m_dic.get_Item(pathHash).OnStoreEnd.Values)
			{
				value.Invoke();
			}
		}, loadMode, priority);
	}

	public static void MarkReference(long index, int markIndex)
	{
		if (Singleton<FSMManager>.p_instance.m_dic.TryGetValue(index, out var value) && !value.marks.Contains(markIndex))
		{
			value.marks.Add(markIndex);
			value.time = Time.time;
		}
	}

	public static void UnmarkReference(long index, int markIndex)
	{
		if (Singleton<FSMManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			if (value.marks.Contains(markIndex))
			{
				value.marks.Remove(markIndex);
				value.time = Time.time;
			}
			value.OnStoreEnd.Remove(markIndex);
		}
	}

	public static NewFsmConfig Get(string path, int markIndex)
	{
		long num = path.GetHashCode();
		FsmConfigData value = null;
		Singleton<FSMManager>.p_instance.m_dic.TryGetValue(num, out value);
		if (value == null)
		{
			Dictionary<long, string> pathDic = new Dictionary<long, string> { { num, path } };
			Store(markIndex, pathDic, null, isSync: true);
			Singleton<FSMManager>.p_instance.m_dic.TryGetValue(num, out value);
		}
		if (value == null)
		{
			return null;
		}
		if (markIndex != 0)
		{
			MarkReference(num, markIndex);
		}
		if (value.config == null || !value.handle.IsValid)
		{
			MJLog.LogError("FSMManager 资源正在加载 但是有其他地方在获取 path = {0}", path, ELogModule.Asset);
		}
		return value.config;
	}

	public static NewFsmConfig GetDebugExist(string path)
	{
		long key = path.GetHashCode();
		if (Singleton<FSMManager>.p_instance.m_dic.TryGetValue(key, out var value) && value.config != null)
		{
			return value.config;
		}
		return null;
	}

	public override void ExitGame()
	{
		base.ExitGame();
		foreach (KeyValuePair<long, FsmConfigData> item in m_dic)
		{
			item.Value.Clear();
		}
		m_dic.Clear();
		m_waitDelete.Clear();
	}
}
