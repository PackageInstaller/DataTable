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

public class MountControlConfigManager : Singleton<MountControlConfigManager>
{
	public delegate AssetOperation DGLoadAssetAsync(string path, Action<UnityEngine.Object, AssetOperation> obj, ExternalManager.ELoadMode mode, LoadPriority priority = LoadPriority.Low);

	private class MountControlConfigData
	{
		public List<int> marks = new List<int>();

		public MountControlConfig config;

		public float time;

		public AssetOperation handle;

		public Dictionary<int, EventListHandler> OnStoreEnd = new Dictionary<int, EventListHandler>();

		public PreloadComponent.EStoreStatus Status;

		public void Clear()
		{
			marks.Clear();
			config = null;
			time = 0f;
			handle.Dispose();
			OnStoreEnd.Clear();
			Status = PreloadComponent.EStoreStatus.None;
		}
	}

	public DGLoadAssetAsync loadHandler;

	private Dictionary<long, MountControlConfigData> m_dic = new Dictionary<long, MountControlConfigData>();

	private List<long> m_waitDelete = new List<long>();

	public override void LateUpdate()
	{
		using (new ProfilerScopeName("MountControlConfigManager::LateUpdate"))
		{
			m_waitDelete.Clear();
			foreach (KeyValuePair<long, MountControlConfigData> item in m_dic)
			{
				if (item.Value.marks.Count <= 0 && (Macro.isLoadingSceneClearPool || Time.time - item.Value.time > ResStrategyMgr.battleConfig.mountCtrlConfigClearTime))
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
		Singleton<MountControlConfigManager>.p_instance?.Update();
		Singleton<MountControlConfigManager>.p_instance?.LateUpdate();
		Macro.isLoadingSceneClearPool = isLoadingSceneClearPool;
	}

	public static bool IsStored(int id)
	{
		return Singleton<MountControlConfigManager>.p_instance.m_dic.ContainsKey(id);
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
			if (!Singleton<MountControlConfigManager>.p_instance.m_dic.ContainsKey(item.Key))
			{
				MountControlConfigData mountControlConfigData = new MountControlConfigData();
				mountControlConfigData.config = null;
				mountControlConfigData.Status = PreloadComponent.EStoreStatus.None;
				Singleton<MountControlConfigManager>.p_instance.m_dic.Add(item.Key, mountControlConfigData);
			}
			MarkReference(item.Key, markIndex);
			PreloadComponent.EStoreStatus status = Singleton<MountControlConfigManager>.p_instance.m_dic.get_Item(item.Key).Status;
			if (status == PreloadComponent.EStoreStatus.Success || status == PreloadComponent.EStoreStatus.Failed)
			{
				action();
				continue;
			}
			Singleton<MountControlConfigManager>.p_instance.m_dic.get_Item(item.Key).OnStoreEnd.TryAdd(markIndex, new EventListHandler());
			Singleton<MountControlConfigManager>.p_instance.m_dic.get_Item(item.Key).OnStoreEnd.get_Item(markIndex).Add(action);
			if (status == PreloadComponent.EStoreStatus.Loading && Singleton<MountControlConfigManager>.p_instance.m_dic.get_Item(item.Key).handle.IsValid)
			{
				_ = Singleton<MountControlConfigManager>.p_instance.m_dic.get_Item(item.Key).marks.Count;
				continue;
			}
			Singleton<MountControlConfigManager>.p_instance.m_dic.get_Item(item.Key).Status = ((Singleton<MountControlConfigManager>.p_instance.loadHandler != null) ? PreloadComponent.EStoreStatus.Loading : PreloadComponent.EStoreStatus.Failed);
			Singleton<MountControlConfigManager>.p_instance.m_dic.get_Item(item.Key).handle = StoreOne(item.Key, item.Value, (isSync || Macro.isForceSyncLoadAsset) ? ExternalManager.ELoadMode.Sync : ExternalManager.ELoadMode.Async, priority);
		}
	}

	private static AssetOperation StoreOne(long pathHash, string path, ExternalManager.ELoadMode loadMode, LoadPriority priority = LoadPriority.Low)
	{
		if (Singleton<MountControlConfigManager>.p_instance.loadHandler == null)
		{
			return default;
		}
		return Singleton<MountControlConfigManager>.p_instance.loadHandler(path, (UnityEngine.Object o, AssetOperation h) =>
		{
			Singleton<MountControlConfigManager>.p_instance.m_dic.get_Item(pathHash).Status = ((o == null) ? PreloadComponent.EStoreStatus.Failed : PreloadComponent.EStoreStatus.Success);
			if (!(o == null))
			{
				MountControlConfig mountControlConfig = o as MountControlConfig;
				if (mountControlConfig != null)
				{
					Singleton<MountControlConfigManager>.p_instance.m_dic.get_Item(pathHash).config = mountControlConfig;
				}
			}
			foreach (EventListHandler value in Singleton<MountControlConfigManager>.p_instance.m_dic.get_Item(pathHash).OnStoreEnd.Values)
			{
				value.Invoke();
			}
		}, loadMode, priority);
	}

	public static void MarkReference(long index, int markIndex)
	{
		if (Singleton<MountControlConfigManager>.p_instance.m_dic.TryGetValue(index, out var value) && !value.marks.Contains(markIndex))
		{
			value.marks.Add(markIndex);
			value.time = Time.time;
		}
	}

	public static void UnmarkReference(long index, int markIndex)
	{
		if (Singleton<MountControlConfigManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			if (value.marks.Contains(markIndex))
			{
				value.marks.Remove(markIndex);
				value.time = Time.time;
			}
			value.OnStoreEnd.Remove(markIndex);
		}
	}

	public static MountControlConfig Get(string path, int markIndex)
	{
		long num = path.GetHashCode();
		MountControlConfigData value = null;
		Singleton<MountControlConfigManager>.p_instance.m_dic.TryGetValue(num, out value);
		if (value == null)
		{
			Dictionary<long, string> pathDic = new Dictionary<long, string> { { num, path } };
			Store(markIndex, pathDic, null, isSync: true);
			Singleton<MountControlConfigManager>.p_instance.m_dic.TryGetValue(num, out value);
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
			MJLog.LogError("MountControlConfig 资源正在加载 但是有其他地方在获取 path = {0}", path, ELogModule.Asset);
		}
		return value.config;
	}

	public static MountControlConfig GetDebugExist(string path)
	{
		long key = path.GetHashCode();
		if (Singleton<MountControlConfigManager>.p_instance.m_dic.TryGetValue(key, out var value) && value.config != null)
		{
			return value.config;
		}
		return null;
	}

	public override void ExitGame()
	{
		base.ExitGame();
		foreach (KeyValuePair<long, MountControlConfigData> item in m_dic)
		{
			item.Value.Clear();
		}
		m_dic.Clear();
		m_waitDelete.Clear();
	}
}
