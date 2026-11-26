using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Gameplay.Utility;
using Lens.Framework.Core;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class CommonManager<TObj> : Singleton<CommonManager<TObj>> where TObj : UnityEngine.Object
{
	private class CacheData
	{
		public TObj obj;

		public List<int> marks = new List<int>();

		public int usingCount;

		public float time;

		public AssetOperation handle;

		public void Clear()
		{
			marks.Clear();
			obj = null;
			usingCount = 0;
			time = 0f;
			handle.Dispose();
		}
	}

	private const int s_release_model_time = 10;

	private Dictionary<long, CacheData> m_dic = new Dictionary<long, CacheData>();

	private List<long> m_waitDelete = new List<long>();

	private string m_TObjTypeName;

	public string TObjTypeTypeName
	{
		get
		{
			if (string.IsNullOrEmpty(m_TObjTypeName))
			{
				m_TObjTypeName = typeof(TObj).Name;
			}
			return m_TObjTypeName;
		}
	}

	public override void LateUpdate()
	{
		using (new ProfilerScopeName(ProfilerNames.Instance.GetSampleName("CommonManager<{0}>::LateUpdate", typeof(TObj))))
		{
			m_waitDelete.Clear();
			foreach (KeyValuePair<long, CacheData> item in m_dic)
			{
				if (item.Value.usingCount <= 0 && item.Value.marks.Count <= 0 && (Macro.isLoadingSceneClearPool || Time.time - item.Value.time > 10f))
				{
					m_waitDelete.Add(item.Key);
				}
			}
			for (int i = 0; i < m_waitDelete.Count; i++)
			{
				long key = m_waitDelete.get_Item(i);
				m_dic.get_Item(key).Clear();
				m_dic.Remove(key);
			}
		}
	}

	public static void ManualUpdate()
	{
		Singleton<CommonManager<TObj>>.p_instance?.Update();
		Singleton<CommonManager<TObj>>.p_instance?.LateUpdate();
	}

	public static bool IsStored(long hash)
	{
		return Singleton<CommonManager<TObj>>.p_instance.m_dic.ContainsKey(hash);
	}

	public static AssetOperation StoreOne(long hash, string path, Action onStoreOneOver, int markEntityid, LoadPriority priority = LoadPriority.Low)
	{
		AssetOperation assetHandle = (Macro.isForceSyncLoadAsset ? AssetManager.Instance.LoadAssetSync<TObj>(path, EAssetOperationModule.World) : AssetManager.Instance.LoadAssetAsync<TObj>(path, EAssetOperationModule.World, null, priority));
		assetHandle.Completed += (AssetHandle h) =>
		{
			UnityEngine.Object assetObject = h.AssetObject;
			if (!(assetObject == null))
			{
				TObj val = assetObject as TObj;
				if (val != null)
				{
					if (!Singleton<CommonManager<TObj>>.p_instance.m_dic.ContainsKey(hash))
					{
						CacheData value = new CacheData
						{
							obj = val,
							usingCount = 0,
							handle = assetHandle
						};
						Singleton<CommonManager<TObj>>.p_instance.m_dic.Add(hash, value);
						if (markEntityid != 0)
						{
							MarkReference(hash, markEntityid);
						}
					}
					else
					{
						assetHandle.Dispose();
					}
				}
			}
			onStoreOneOver?.Invoke();
		};
		return assetHandle;
	}

	public static bool MarkReference(long hash, int entityid)
	{
		bool result = false;
		if (Singleton<CommonManager<TObj>>.p_instance.m_dic.TryGetValue(hash, out var value) && !value.marks.Contains(entityid))
		{
			value.marks.Add(entityid);
			value.time = Time.time;
			result = true;
		}
		return result;
	}

	public static void UnmarkReference(long hash, int entityid)
	{
		if (Singleton<CommonManager<TObj>>.p_instance.m_dic.TryGetValue(hash, out var value) && value.marks.Contains(entityid))
		{
			value.marks.Remove(entityid);
			value.time = Time.time;
		}
	}

	public static TObj Get(string path)
	{
		long key = path.GetHashCode();
		TObj result = null;
		Singleton<CommonManager<TObj>>.p_instance.m_dic.TryGetValue(key, out var value);
		if (value != null)
		{
			return value.obj;
		}
		return result;
	}

	public override void ExitGame()
	{
		base.ExitGame();
		foreach (KeyValuePair<long, CacheData> item in m_dic)
		{
			item.Value.Clear();
		}
		m_dic.Clear();
		m_waitDelete.Clear();
	}
}
