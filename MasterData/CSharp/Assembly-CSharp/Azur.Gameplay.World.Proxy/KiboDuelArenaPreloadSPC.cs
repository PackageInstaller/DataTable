using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public class KiboDuelArenaPreloadSPC : SProxyComponent
{
	private const int MAX_LOADING_TIME = 20;

	private float m_StartPreloadTime = -1f;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	public void StartPreload()
	{
		m_StartPreloadTime = Time.time;
		AzurWorld.KiboDuelArenaMgr.StartPreload();
	}

	public bool IsLoadDone()
	{
		if (Time.time - m_StartPreloadTime >= 20f)
		{
			return true;
		}
		return AzurWorld.KiboDuelArenaMgr.CheckPreloadEnd();
	}

	public float GetPreloadProgress()
	{
		return AzurWorld.KiboDuelArenaMgr.GetPreloadProgress();
	}
}
