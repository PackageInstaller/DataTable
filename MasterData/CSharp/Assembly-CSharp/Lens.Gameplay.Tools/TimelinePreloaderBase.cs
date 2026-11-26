using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[Serializable]
public class TimelinePreloaderBase : IDisposable
{
	public string name;

	public float useTime;

	[NonSerialized]
	protected AssetPreloader m_Preloader;

	[NonSerialized]
	protected List<AssetOperation> m_Operations = new List<AssetOperation>();

	public ETimelinePreloadStatus status { get; protected set; }

	public virtual void Dispose()
	{
		DisposePreload();
		foreach (AssetOperation operation in m_Operations)
		{
			operation.Dispose(0f);
		}
		m_Operations.Clear();
		status = ETimelinePreloadStatus.None;
	}

	protected void DisposePreload()
	{
		if (m_Preloader != null)
		{
			m_Preloader.Dispose();
			m_Preloader = null;
		}
	}

	public void Preload()
	{
		if (status == ETimelinePreloadStatus.None)
		{
			DisposePreload();
			status = ETimelinePreloadStatus.Loading;
			m_Preloader = AssetPreloader.Create(name);
			m_Preloader.SetCallback(OnPreloadComplete);
			StartPreload();
		}
	}

	protected virtual void StartPreload()
	{
		throw new NotImplementedException();
	}

	protected virtual void OnPreloadDone()
	{
		throw new NotImplementedException();
	}

	protected void PreloadAsset<T>(string path) where T : UnityEngine.Object
	{
		if (Application.isPlaying)
		{
			m_Preloader.Preload<T>(path);
		}
	}

	private void OnPreloadComplete(bool isOk)
	{
		if (isOk)
		{
			OnPreloadDone();
			status = ETimelinePreloadStatus.LoadSuccess;
		}
		else
		{
			MJLog.LogError("资源预加载异常 {0}", name, ELogModule.Asset);
			status = ETimelinePreloadStatus.LoadError;
		}
		DisposePreload();
	}

	public void CheckReady()
	{
		if (status != ETimelinePreloadStatus.CheckReady && status != ETimelinePreloadStatus.LoadSuccess)
		{
			if (status == ETimelinePreloadStatus.None || status == ETimelinePreloadStatus.Loading)
			{
				DisposePreload();
				OnPreloadDone();
			}
			status = ETimelinePreloadStatus.CheckReady;
		}
	}
}
