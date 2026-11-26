using System;
using System.Collections.Generic;
using System.Diagnostics;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene;

public class WorldSceneAssetLoader
{
	private ProfilerMarker m_loadAssetMarker = new ProfilerMarker("[Big world]Load Asset");

	private ProfilerMarker m_loadAssetCallbackMarker = new ProfilerMarker("[Big world]Load Asset Callback");

	private Queue<SceneLoadAssetInfo> m_loadQueue = new Queue<SceneLoadAssetInfo>();

	public int maxLoadsPerFrame = 200;

	private int m_highPriorityMax;

	private int m_highPriorityLoadingCount;

	private string m_sceneName;

	private uint m_loaderVersionIndex;

	private Stopwatch m_Stopwatch = new Stopwatch();

	public int highPriorityMax => m_highPriorityMax;

	public int highPriorityLoadingCount => m_highPriorityLoadingCount;

	public void LoadAsset(string filePath, EPriority priority, Action<AssetHandle, AssetHandle> callback)
	{
		if (priority <= EPriority.BeforeLoaded)
		{
			m_highPriorityMax++;
		}
		if (priority < EPriority.BeforeLoaded)
		{
			_LoadAsset(filePath, priority, callback);
			return;
		}
		SceneLoadAssetInfo sceneLoadAssetInfo = PoolClassNoLock<SceneLoadAssetInfo>.Get();
		sceneLoadAssetInfo.Init(filePath, priority, callback);
		m_loadQueue.Enqueue(sceneLoadAssetInfo);
	}

	public void Update()
	{
		if (m_loadQueue.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < maxLoadsPerFrame; i++)
		{
			if (m_loadQueue.Count <= 0)
			{
				break;
			}
			SceneLoadAssetInfo sceneLoadAssetInfo = m_loadQueue.Dequeue();
			_LoadAsset(sceneLoadAssetInfo.filePath, sceneLoadAssetInfo.priority, sceneLoadAssetInfo.callback);
			PoolClassNoLock<SceneLoadAssetInfo>.Release(sceneLoadAssetInfo);
		}
	}

	private void _LoadAsset(string filePath, EPriority priority, Action<AssetHandle, AssetHandle> callback)
	{
		try
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			AssetHandle assetHandle = AzurAssets.LoadAsset<UnityEngine.Object>(filePath, !Macro.isForceSyncLoadAsset);
			LoadAssetContext loadAssetContext = PoolClassNoLock<LoadAssetContext>.Get();
			loadAssetContext.Init(assetHandle, priority, callback, m_loaderVersionIndex);
			_ = Time.realtimeSinceStartup;
			assetHandle.Completed += (AssetHandle handle) =>
			{
				float realtimeSinceStartup2 = Time.realtimeSinceStartup;
				OnLoadCompleted(handle, loadAssetContext);
				_ = Time.realtimeSinceStartup;
			};
		}
		catch (Exception)
		{
			if (priority <= EPriority.BeforeLoaded)
			{
				m_highPriorityLoadingCount++;
			}
		}
		finally
		{
		}
	}

	private void OnLoadCompleted(AssetHandle handle, LoadAssetContext loadAssetContext)
	{
		if (loadAssetContext.loaderVersionIndex != m_loaderVersionIndex)
		{
			loadAssetContext.originalHandle.Release();
			PoolClassNoLock<LoadAssetContext>.Release(loadAssetContext);
			return;
		}
		loadAssetContext.callback(loadAssetContext.originalHandle, handle);
		if (loadAssetContext.priority <= EPriority.BeforeLoaded)
		{
			m_highPriorityLoadingCount++;
		}
		PoolClassNoLock<LoadAssetContext>.Release(loadAssetContext);
	}

	public void Clear()
	{
		m_loadQueue.Clear();
		m_highPriorityMax = 0;
		m_highPriorityLoadingCount = 0;
		m_loaderVersionIndex++;
	}
}
