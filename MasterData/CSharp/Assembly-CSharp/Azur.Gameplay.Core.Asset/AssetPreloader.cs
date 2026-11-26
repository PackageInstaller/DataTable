using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.Core.Asset;

public class AssetPreloader : IDisposable
{
	private int m_Version;

	private List<AssetOperation> m_Operations;

	private Action<bool> m_Callback;

	private Action<AssetPreloader> m_OnDispose;

	private float m_ExpireTime;

	private bool m_ClearAndDispose;

	private bool m_NeedCheckAllCallback;

	public string name { get; private set; }

	public bool isDispose { get; private set; }

	public int count { get; private set; }

	public bool isLoadEnd { get; private set; }

	private AssetPreloader()
	{
	}

	public static AssetPreloader Create(string name)
	{
		AssetPreloader assetPreloader = new AssetPreloader();
		assetPreloader.name = name;
		assetPreloader.isDispose = false;
		assetPreloader.count = 0;
		assetPreloader.isLoadEnd = false;
		assetPreloader.m_Version = 0;
		assetPreloader.m_Operations = new List<AssetOperation>();
		assetPreloader.m_Callback = null;
		if (Application.isPlaying)
		{
			UpdateSource.AddUpdateEventHandler(assetPreloader.OnUpdate, "AssetPreloader-Update");
		}
		return assetPreloader;
	}

	private static void DisposeStaticPreloadersForPlayMode()
	{
	}

	public void SetCallback(Action<bool> callback)
	{
		m_Callback = callback;
	}

	public void SetOnDispose(Action<AssetPreloader> onDispose)
	{
		m_OnDispose = onDispose;
	}

	public void SetAutoClear(float expireTime = 60f, bool clearAndDispose = true)
	{
		m_ExpireTime = Time.time + expireTime;
		m_ClearAndDispose = clearAndDispose;
	}

	private void OnUpdate()
	{
		if (m_NeedCheckAllCallback)
		{
			m_NeedCheckAllCallback = false;
			CheckIsAllCallback();
		}
		if (isLoadEnd && count > 0 && Time.time > m_ExpireTime)
		{
			bool clearAndDispose = m_ClearAndDispose;
			Clear();
			if (clearAndDispose)
			{
				Dispose();
			}
		}
	}

	public void Preload<T>(string assetPath, Action<bool> callback = null, EAssetOperationModule operationModule = EAssetOperationModule.Preloader, LoadPriority priority = LoadPriority.Low) where T : UnityEngine.Object
	{
		if (isDispose)
		{
			MJLog.LogError("AssetPreloader.Preload 使用了已经释放的对象", ELogModule.Asset);
		}
		isLoadEnd = false;
		count++;
		int version = m_Version;
		AssetOperation item = AssetManager.Instance.LoadAssetAsync<T>(assetPath, operationModule, (AssetOperation oper) =>
		{
			if (isDispose || version != m_Version)
			{
				callback?.Invoke(obj: false);
			}
			else
			{
				callback?.Invoke(oper.IsValid);
			}
			CheckIsAllCallback();
		}, priority);
		m_Operations.Add(item);
		m_NeedCheckAllCallback = true;
	}

	public void PreloadGameObject(string assetPath, Action<bool> callback = null, EAssetOperationModule operationModule = EAssetOperationModule.Preloader, LoadPriority priority = LoadPriority.Low)
	{
		Preload<GameObject>(assetPath, callback, operationModule, priority);
	}

	private void CheckIsAllCallback()
	{
		if (isDispose || count != m_Operations.Count)
		{
			return;
		}
		bool flag = true;
		bool flag2 = false;
		foreach (AssetOperation operation in m_Operations)
		{
			if (!operation.IsValid)
			{
				flag2 = true;
			}
			else if (!operation.IsDone)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			isLoadEnd = true;
			m_Callback?.Invoke(!flag2);
		}
	}

	public void Clear(float cacheDuration = 10f)
	{
		if (isDispose)
		{
			return;
		}
		foreach (AssetOperation operation in m_Operations)
		{
			operation.Dispose(cacheDuration);
		}
		m_Operations.Clear();
		count = 0;
		isLoadEnd = false;
		m_Version++;
		m_ExpireTime = 0f;
		m_ClearAndDispose = false;
		m_NeedCheckAllCallback = false;
	}

	public void Dispose()
	{
		if (!isDispose)
		{
			if (Application.isPlaying)
			{
				UpdateSource.RemoveUpdateEventHandler(OnUpdate);
			}
			Clear();
			isDispose = true;
			m_OnDispose?.Invoke(this);
			m_OnDispose = null;
			name = null;
			m_Version = 0;
			m_Operations = null;
			m_Callback = null;
		}
	}
}
