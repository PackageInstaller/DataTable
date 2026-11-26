using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class BakeAnimationConfigManager : Singleton<BakeAnimationConfigManager>
{
	public delegate AssetOperation DGLoadAssetAsync(string path, Action<UnityEngine.Object, AssetOperation> obj, ExternalManager.ELoadMode mode, LoadPriority priority = LoadPriority.Low);

	private class BakeAnimationConfigData
	{
		public List<int> marks = new List<int>();

		public StateBakeAnimationConfig config;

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

	private Dictionary<long, BakeAnimationConfigData> m_dic = new Dictionary<long, BakeAnimationConfigData>();

	private List<long> m_waitDelete = new List<long>();

	public override void LateUpdate()
	{
		using (new ProfilerScopeName("BakeAnimationConfigManager::LateUpdate"))
		{
			m_waitDelete.Clear();
			foreach (KeyValuePair<long, BakeAnimationConfigData> item in m_dic)
			{
				if (item.Value.marks.Count <= 0 && (Macro.isLoadingSceneClearPool || Time.time - item.Value.time > ResStrategyMgr.battleConfig.backAnimationConfigClearTime))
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
		Singleton<BakeAnimationConfigManager>.p_instance?.Update();
		Singleton<BakeAnimationConfigManager>.p_instance?.LateUpdate();
		Macro.isLoadingSceneClearPool = isLoadingSceneClearPool;
	}

	public static bool IsStored(int id)
	{
		return Singleton<BakeAnimationConfigManager>.p_instance.m_dic.ContainsKey(id);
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
			if (!Singleton<BakeAnimationConfigManager>.p_instance.m_dic.ContainsKey(item.Key))
			{
				BakeAnimationConfigData bakeAnimationConfigData = new BakeAnimationConfigData();
				bakeAnimationConfigData.config = null;
				bakeAnimationConfigData.Status = PreloadComponent.EStoreStatus.None;
				Singleton<BakeAnimationConfigManager>.p_instance.m_dic.Add(item.Key, bakeAnimationConfigData);
			}
			MarkReference(item.Key, markIndex);
			PreloadComponent.EStoreStatus status = Singleton<BakeAnimationConfigManager>.p_instance.m_dic.get_Item(item.Key).Status;
			if (status == PreloadComponent.EStoreStatus.Success || status == PreloadComponent.EStoreStatus.Failed)
			{
				action();
				continue;
			}
			Singleton<BakeAnimationConfigManager>.p_instance.m_dic.get_Item(item.Key).OnStoreEnd.TryAdd(markIndex, new EventListHandler());
			Singleton<BakeAnimationConfigManager>.p_instance.m_dic.get_Item(item.Key).OnStoreEnd.get_Item(markIndex).Add(action);
			if (status == PreloadComponent.EStoreStatus.Loading && Singleton<BakeAnimationConfigManager>.p_instance.m_dic.get_Item(item.Key).handle.IsValid)
			{
				_ = Singleton<BakeAnimationConfigManager>.p_instance.m_dic.get_Item(item.Key).marks.Count;
				continue;
			}
			Singleton<BakeAnimationConfigManager>.p_instance.m_dic.get_Item(item.Key).Status = ((Singleton<BakeAnimationConfigManager>.p_instance.loadHandler != null) ? PreloadComponent.EStoreStatus.Loading : PreloadComponent.EStoreStatus.Failed);
			Singleton<BakeAnimationConfigManager>.p_instance.m_dic.get_Item(item.Key).handle = StoreOne(item.Key, item.Value, (isSync || Macro.isForceSyncLoadAsset) ? ExternalManager.ELoadMode.Sync : ExternalManager.ELoadMode.Async, priority);
		}
	}

	private static AssetOperation StoreOne(long pathHash, string path, ExternalManager.ELoadMode loadMode, LoadPriority priority = LoadPriority.Low)
	{
		if (Singleton<BakeAnimationConfigManager>.p_instance.loadHandler == null)
		{
			return default;
		}
		return Singleton<BakeAnimationConfigManager>.p_instance.loadHandler(path, (UnityEngine.Object o, AssetOperation h) =>
		{
			Singleton<BakeAnimationConfigManager>.p_instance.m_dic.get_Item(pathHash).Status = ((o == null) ? PreloadComponent.EStoreStatus.Failed : PreloadComponent.EStoreStatus.Success);
			if (!(o == null))
			{
				StateBakeAnimationConfig stateBakeAnimationConfig = o as StateBakeAnimationConfig;
				if (stateBakeAnimationConfig != null)
				{
					Singleton<BakeAnimationConfigManager>.p_instance.m_dic.get_Item(pathHash).config = stateBakeAnimationConfig;
				}
			}
			foreach (EventListHandler value in Singleton<BakeAnimationConfigManager>.p_instance.m_dic.get_Item(pathHash).OnStoreEnd.Values)
			{
				value.Invoke();
			}
		}, loadMode, priority);
	}

	public static void MarkReference(long index, int markIndex)
	{
		if (Singleton<BakeAnimationConfigManager>.p_instance.m_dic.TryGetValue(index, out var value) && !value.marks.Contains(markIndex))
		{
			value.marks.Add(markIndex);
			value.time = Time.time;
		}
	}

	public static void UnmarkReference(long index, int markIndex)
	{
		if (Singleton<BakeAnimationConfigManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			if (value.marks.Contains(markIndex))
			{
				value.marks.Remove(markIndex);
				value.time = Time.time;
			}
			value.OnStoreEnd.Remove(markIndex);
		}
	}

	public static StateBakeAnimationConfig Get(string path, int markIndex)
	{
		long num = path.GetHashCode();
		BakeAnimationConfigData value = null;
		Singleton<BakeAnimationConfigManager>.p_instance.m_dic.TryGetValue(num, out value);
		if (value == null)
		{
			Dictionary<long, string> pathDic = new Dictionary<long, string> { { num, path } };
			Store(markIndex, pathDic, null, isSync: true);
			Singleton<BakeAnimationConfigManager>.p_instance.m_dic.TryGetValue(num, out value);
		}
		if (value == null)
		{
			return null;
		}
		if (markIndex != 0)
		{
			MarkReference(num, markIndex);
		}
		if (!(value.config == null))
		{
			_ = value.handle.IsValid;
		}
		return value.config;
	}

	public static StateBakeAnimationConfig GetDebugExist(string path)
	{
		long key = path.GetHashCode();
		if (Singleton<BakeAnimationConfigManager>.p_instance.m_dic.TryGetValue(key, out var value) && value.config != null)
		{
			return value.config;
		}
		return null;
	}

	public override void ExitGame()
	{
		base.ExitGame();
		foreach (KeyValuePair<long, BakeAnimationConfigData> item in m_dic)
		{
			item.Value.Clear();
		}
		m_dic.Clear();
		m_waitDelete.Clear();
	}
}
