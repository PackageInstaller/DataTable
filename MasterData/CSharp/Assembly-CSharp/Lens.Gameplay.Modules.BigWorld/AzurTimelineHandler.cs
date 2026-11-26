using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AzurTimelineHandler
{
	private AzurTimelineWrapper m_AzurTimeline;

	private Action<AzurTimelineHandler> m_CallBack;

	public List<UnityEngine.Object> cachedNewObjs;

	public float Duration => m_AzurTimeline.GetDuration();

	public void OnReset()
	{
		m_AzurTimeline = null;
		m_CallBack = null;
		ClearCachedNewObjs();
	}

	public void Init(AzurTimelineWrapper azurTImeline)
	{
		m_AzurTimeline = azurTImeline;
	}

	public void Destroy()
	{
		AzurWorld.WorldCameraMgr.DestroyTimelineWrapper(m_AzurTimeline.Id);
		OnReset();
		PoolManager.Instance.FastRecycle(this);
		ClearCachedNewObjs();
	}

	public void AddTimeEndCallBack(Action<AzurTimelineHandler> callBack, bool autoDestroy)
	{
		m_CallBack = (Action<AzurTimelineHandler>)Delegate.Combine(m_CallBack, callBack);
	}

	private void ClearCachedNewObjs()
	{
		if (cachedNewObjs == null)
		{
			return;
		}
		foreach (UnityEngine.Object cachedNewObj in cachedNewObjs)
		{
			if (cachedNewObj != null)
			{
				AssetManager.Instance.DestroyNewAsset(cachedNewObj);
			}
		}
		cachedNewObjs.Clear();
		cachedNewObjs = null;
	}

	public void Play()
	{
		m_AzurTimeline?.Play();
	}

	public void Stop()
	{
		m_AzurTimeline?.Stop();
	}

	public void Update(float dTime)
	{
		m_AzurTimeline?.Tick(dTime);
	}
}
