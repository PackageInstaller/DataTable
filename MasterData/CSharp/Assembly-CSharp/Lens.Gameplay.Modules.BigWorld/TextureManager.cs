using System;
using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class TextureManager : Singleton<TextureManager>
{
	public class TextureData
	{
		public List<int> marks = new List<int>();

		public Texture2D texture;

		public int usingCount;

		public float time;

		public AssetHandle handle;
	}

	public delegate AssetHandle DGLoadAssetAsync(string path, Action<UnityEngine.Object, AssetHandle> obj, ExternalManager.ELoadMode mode, LoadPriority priority = LoadPriority.Low);

	public DGLoadAssetAsync loadHandler;

	private Dictionary<long, TextureData> m_dic = new Dictionary<long, TextureData>();

	private List<long> m_waitDelete = new List<long>();

	public override void LateUpdate()
	{
		m_waitDelete.Clear();
		foreach (KeyValuePair<long, TextureData> item in m_dic)
		{
			if (item.Value.usingCount <= 0 && item.Value.marks.Count <= 0 && (Macro.isLoadingSceneClearPool || Time.time - item.Value.time > ResStrategyMgr.battleConfig.SkillTextureClearTime))
			{
				m_waitDelete.Add(item.Key);
			}
		}
		for (int i = 0; i < m_waitDelete.Count; i++)
		{
			long key = m_waitDelete.get_Item(i);
			m_dic.get_Item(key).handle?.Release();
			m_dic.Remove(m_waitDelete.get_Item(i));
		}
	}

	public void ManualGC()
	{
		bool isLoadingSceneClearPool = Macro.isLoadingSceneClearPool;
		Macro.isLoadingSceneClearPool = true;
		Singleton<TextureManager>.p_instance?.Update();
		Singleton<TextureManager>.p_instance?.LateUpdate();
		Macro.isLoadingSceneClearPool = isLoadingSceneClearPool;
	}

	public static void Store(TextureStoreData[] data, Action onStoreOver)
	{
		int count = data.Length;
		if (data.Length == 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		Action onStoreOver2 = () =>
		{
			count--;
			if (count <= 0)
			{
				onStoreOver?.Invoke();
			}
		};
		for (int num = 0; num < data.Length; num++)
		{
			StoreOne(data[num], onStoreOver2);
		}
	}

	public static void Store(Dictionary<long, TextureStoreData> data, Action onStoreOver, LoadPriority priority = LoadPriority.Low)
	{
		int count = data.Count;
		if (data.Count <= 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		Action onStoreOver2 = () =>
		{
			count--;
			if (count <= 0)
			{
				onStoreOver?.Invoke();
			}
		};
		foreach (KeyValuePair<long, TextureStoreData> datum in data)
		{
			StoreOne(datum.Value, onStoreOver2, priority);
		}
	}

	public static void StoreOne(TextureStoreData data, Action onStoreOver, LoadPriority priority = LoadPriority.Low)
	{
		long index = data.index;
		if (!Singleton<TextureManager>.p_instance.m_dic.ContainsKey(index))
		{
			Singleton<TextureManager>.p_instance.loadHandler?.Invoke(data.path, (UnityEngine.Object o, AssetHandle h) =>
			{
				TextureData value = new TextureData
				{
					texture = (o as Texture2D),
					usingCount = 1,
					handle = h
				};
				Singleton<TextureManager>.p_instance.m_dic.Add(index, value);
				onStoreOver?.Invoke();
				onStoreOver = null;
			}, Macro.isForceSyncLoadAsset ? ExternalManager.ELoadMode.Sync : ExternalManager.ELoadMode.Async, priority);
		}
		else
		{
			onStoreOver?.Invoke();
		}
	}

	public static void MarkReference(long index, int markIndex)
	{
		if (Singleton<TextureManager>.p_instance.m_dic.TryGetValue(index, out var value) && !value.marks.Contains(markIndex))
		{
			value.marks.Add(markIndex);
			value.time = Time.time;
		}
	}

	public static void UnmarkReference(long index, int markIndex)
	{
		if (Singleton<TextureManager>.p_instance.m_dic.TryGetValue(index, out var value) && value.marks.Contains(markIndex))
		{
			value.marks.Remove(markIndex);
			value.time = Time.time;
		}
	}

	public static Texture2D Get(long index)
	{
		return Singleton<TextureManager>.p_instance.m_dic.get_Item(index).texture;
	}

	public static void Free(long index)
	{
		if (Singleton<TextureManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			value.usingCount--;
			value.time = Time.time;
		}
	}
}
