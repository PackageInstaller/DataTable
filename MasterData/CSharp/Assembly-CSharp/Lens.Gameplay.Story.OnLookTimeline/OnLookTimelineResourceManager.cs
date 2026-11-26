using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Story.OnLookTimeline;

public sealed class OnLookTimelineResourceManager
{
	private struct Entry
	{
		public GameObject Instance;

		public AssetOperation Handle;
	}

	private readonly Dictionary<long, Entry> m_Loaded = new Dictionary<long, Entry>();

	public GameObject Load(long id, Transform parent)
	{
		if (m_Loaded.TryGetValue(id, out var value) && value.Instance != null)
		{
			return value.Instance;
		}
		string text = "Assets/ResourcesAssets/OnLookTimelinePrefabPath/OnLookTimeline_" + id + "_Bindings.prefab";
		AssetOperation handle = AssetManager.Instance.LoadAssetSync<GameObject>(text, EAssetOperationModule.Story);
		if (!handle.Success)
		{
			MJLog.LogError("[OnLookTimeline] ResMgr.Load failed id={0} path={1}", id, text, ELogModule.Story);
			handle.Dispose();
			return null;
		}
		GameObject asset = handle.GetAsset<GameObject>();
		if (asset == null)
		{
			MJLog.LogError("[OnLookTimeline] ResMgr.Load: GetAsset<GameObject> returned null. id={0} path={1}", id, text, ELogModule.Story);
			handle.Dispose();
			return null;
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(asset, parent);
		m_Loaded.set_Item(id, new Entry
		{
			Instance = gameObject,
			Handle = handle
		});
		return gameObject;
	}

	public void LoadAsync(long id, Transform parent, Action<GameObject> onLoaded)
	{
		if (m_Loaded.TryGetValue(id, out var value) && value.Instance != null)
		{
			onLoaded?.Invoke(value.Instance);
			return;
		}
		string path = "Assets/ResourcesAssets/OnLookTimelinePrefabPath/OnLookTimeline_" + id + "_Bindings.prefab";
		AssetManager.Instance.LoadAssetAsync<GameObject>(path, EAssetOperationModule.Story, (AssetOperation handle) =>
		{
			if (!handle.Success)
			{
				MJLog.LogError("[OnLookTimeline] ResMgr.LoadAsync failed id={0} path={1}", id, path, ELogModule.Story);
				handle.Dispose();
				onLoaded?.Invoke(null);
			}
			else
			{
				GameObject asset = handle.GetAsset<GameObject>();
				if (asset == null)
				{
					MJLog.LogError("[OnLookTimeline] ResMgr.LoadAsync: GetAsset<GameObject> returned null. id={0} path={1}", id, path, ELogModule.Story);
					handle.Dispose();
					onLoaded?.Invoke(null);
				}
				else if (parent == null)
				{
					handle.Dispose();
					onLoaded?.Invoke(null);
				}
				else
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(asset, parent);
					m_Loaded.set_Item(id, new Entry
					{
						Instance = gameObject,
						Handle = handle
					});
					onLoaded?.Invoke(gameObject);
				}
			}
		});
	}

	public void Release(long id)
	{
		if (m_Loaded.TryGetValue(id, out var value))
		{
			DestroyEntry(value);
			m_Loaded.Remove(id);
		}
	}

	public void Release(GameObject instance)
	{
		if (instance == null)
		{
			return;
		}
		long id = 0L;
		bool flag = false;
		foreach (KeyValuePair<long, Entry> item in m_Loaded)
		{
			if (item.Value.Instance == instance)
			{
				id = item.Key;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			Release(id);
		}
	}

	public void ReleaseAll()
	{
		foreach (KeyValuePair<long, Entry> item in m_Loaded)
		{
			DestroyEntry(item.Value);
		}
		m_Loaded.Clear();
	}

	private static void DestroyEntry(Entry entry)
	{
		if (entry.Instance != null)
		{
			UnityEngine.Object.Destroy(entry.Instance);
		}
		entry.Handle.Dispose();
	}
}
