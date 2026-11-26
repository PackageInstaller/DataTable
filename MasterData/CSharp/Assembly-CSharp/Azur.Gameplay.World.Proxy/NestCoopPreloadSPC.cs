using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public class NestCoopPreloadSPC : SProxyComponent
{
	private const float MAX_LOADING_TIME = 6f;

	private float m_StartPreloadTime = -1f;

	private bool m_IsLoadTimeout;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	public void StartPreload()
	{
		m_StartPreloadTime = Time.time;
		m_IsLoadTimeout = false;
		AzurWorld.NestCoopKiboDuelMgr.CreateNpc();
	}

	private bool CheckNestCoopPreload()
	{
		return AzurWorld.NestCoopKiboDuelMgr.CheckLoadEnd();
	}

	public bool IsLoadDone()
	{
		return CheckNestCoopPreload();
	}

	public float GetProgress()
	{
		return (CheckNestCoopPreload() || m_IsLoadTimeout) ? 1 : 0;
	}
}
