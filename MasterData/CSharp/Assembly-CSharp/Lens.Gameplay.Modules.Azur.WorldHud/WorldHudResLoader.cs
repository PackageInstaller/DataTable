using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Log;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class WorldHudResLoader
{
	private struct LoadRequest
	{
		public int uuid;

		public string path;

		public Action<int, GameObject> cb;

		public LoadPriority priority;
	}

	private static List<int> m_LoadRequestQueue = new List<int>(20);

	private static Dictionary<int, LoadRequest> m_LoadRequest = new Dictionary<int, LoadRequest>(20);

	private static GOLoader m_Loader;

	private static GameObject m_defaultRoot;

	private static GOLoader loader
	{
		get
		{
			if (m_Loader == null)
			{
				m_Loader = PrefabManager.Instance.GetLoader("WorldHudResLoader");
				m_Loader.UpdateSetting(GOLoaderSetting.Get(10, 40, 20, 0, 60f));
			}
			return m_Loader;
		}
	}

	public void Init(GameObject defaultRoot)
	{
		m_defaultRoot = defaultRoot;
	}

	public void Dispose()
	{
		m_LoadRequestQueue.Clear();
		m_LoadRequest.Clear();
		m_defaultRoot = null;
		m_Loader?.Dispose();
		m_Loader = null;
	}

	public void DoGc()
	{
		m_Loader?.DisposeUnUsingPools();
	}

	public void Instantiate(int uuid, string path, Action<int, GameObject> cb = null, bool sync = false, LoadPriority priority = LoadPriority.High)
	{
		if (sync)
		{
			ProcessRequest(uuid, path, cb, sync: true, priority);
		}
		else if (!m_LoadRequest.ContainsKey(uuid))
		{
			m_LoadRequest.Add(uuid, new LoadRequest
			{
				uuid = uuid,
				path = path,
				cb = cb,
				priority = priority
			});
			m_LoadRequestQueue.Add(uuid);
		}
	}

	public void Recycle(int uuid, string path, GameObject obj, bool usePool)
	{
		if (m_LoadRequest.ContainsKey(uuid))
		{
			m_LoadRequest.Remove(uuid);
			m_LoadRequestQueue.Remove(uuid);
		}
		if (obj != null)
		{
			if (usePool)
			{
				Recycle2Pool(path, obj);
			}
			else
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
	}

	public void PreLoadResource(string path, bool sync = true)
	{
		AssetPreloader assetPreloader = AssetPreloader.Create("WorldHudResLoader");
		assetPreloader.SetAutoClear();
		assetPreloader.Preload<GameObject>(path);
	}

	public void Update(float dtime)
	{
		for (int num = m_LoadRequestQueue.Count - 1; num >= 0; num--)
		{
			try
			{
				int key = m_LoadRequestQueue.get_Item(num);
				LoadRequest loadRequest = m_LoadRequest.get_Item(key);
				ProcessRequest(loadRequest.uuid, loadRequest.path, loadRequest.cb, sync: false, loadRequest.priority);
			}
			catch (Exception ex)
			{
				MJLog.LogError(ex.ToString());
			}
		}
		m_LoadRequestQueue.Clear();
	}

	private void ProcessRequest(int uuid, string path, Action<int, GameObject> cb, bool sync = false, LoadPriority priority = LoadPriority.High)
	{
		loader.SpawnAsync(path, (uint _, GameObject go) =>
		{
			InstantiateCallBack(uuid, path, go);
		}, m_defaultRoot.transform, defaultActive: true, EAssetOperationModule.GOLoader, priority);
	}

	private void InstantiateCallBack(int uuid, string path, GameObject obj)
	{
		if (obj == null)
		{
			MJLog.LogError("[WorldHudResLoader] HUD GameObject load failed. uuid:{0}, path:{1}", uuid, path);
		}
		if (m_LoadRequest.ContainsKey(uuid))
		{
			LoadRequest loadRequest = m_LoadRequest.get_Item(uuid);
			m_LoadRequest.Remove(uuid);
			m_LoadRequestQueue.Remove(uuid);
			loadRequest.cb?.Invoke(uuid, obj);
		}
		else
		{
			Recycle2Pool(path, obj);
		}
	}

	private void Recycle2Pool(string path, GameObject obj)
	{
		m_Loader?.Recycle(obj);
	}
}
