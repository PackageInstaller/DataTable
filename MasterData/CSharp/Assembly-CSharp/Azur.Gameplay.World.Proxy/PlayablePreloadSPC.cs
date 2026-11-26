using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public class PlayablePreloadSPC : SProxyComponent
{
	private const float MAX_LOADING_TIME = 10f;

	private readonly List<PlayablePreloadComponent> m_PreloadComponents = new List<PlayablePreloadComponent>();

	private float m_StartPreloadTime = -1f;

	private bool m_IsTimeout;

	private bool m_IsCompletionLogged;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		OnReset();
	}

	public void StartPreload(List<int> playableIds)
	{
		OnReset();
		if (playableIds == null || playableIds.Count == 0)
		{
			return;
		}
		m_StartPreloadTime = Time.time;
		foreach (int playableId in playableIds)
		{
			if (playableId <= 0)
			{
				continue;
			}
			PlayableUnit playableUnit = AzurWorld.PlayableUnitMgr.GetUnit(playableId) ?? AzurWorld.PlayableUnitMgr.CreateUnit(playableId);
			if (playableUnit == null)
			{
				MJLog.LogError("副本预加载玩法创建失败，玩法ID：{0}", playableId, ELogModule.Dungeon);
				continue;
			}
			PlayablePreloadComponent component = playableUnit.GetComponent<PlayablePreloadComponent>();
			if (component != null && !m_PreloadComponents.Contains(component))
			{
				playableUnit.SetIgnoreAoi(ignore: true);
				m_PreloadComponents.Add(component);
				component.PreloadAutoGenerate();
			}
		}
	}

	public bool IsLoadDone()
	{
		if (IsTimeout())
		{
			return true;
		}
		if (m_PreloadComponents.Count == 0)
		{
			LogPreloadCompleted();
			return true;
		}
		foreach (PlayablePreloadComponent preloadComponent in m_PreloadComponents)
		{
			if (preloadComponent.GetProgress() < 1f)
			{
				return false;
			}
		}
		LogPreloadCompleted();
		return true;
	}

	public float GetProgress()
	{
		if (IsTimeout())
		{
			return 1f;
		}
		if (m_PreloadComponents.Count == 0)
		{
			LogPreloadCompleted();
			return 1f;
		}
		float num = 0f;
		foreach (PlayablePreloadComponent preloadComponent in m_PreloadComponents)
		{
			num += preloadComponent.GetProgress();
		}
		num /= (float)m_PreloadComponents.Count;
		if (num >= 1f)
		{
			LogPreloadCompleted();
		}
		return num;
	}

	private bool IsTimeout()
	{
		if (m_IsTimeout)
		{
			return true;
		}
		if (m_StartPreloadTime < 0f)
		{
			return false;
		}
		if (Time.time - m_StartPreloadTime < 10f)
		{
			return false;
		}
		m_IsTimeout = true;
		return true;
	}

	private void LogPreloadCompleted()
	{
		if (!m_IsCompletionLogged && !(m_StartPreloadTime < 0f))
		{
			m_IsCompletionLogged = true;
		}
	}

	private void OnReset()
	{
		if (m_StartPreloadTime >= 0f && !m_IsCompletionLogged)
		{
			_ = m_IsTimeout;
		}
		foreach (PlayablePreloadComponent preloadComponent in m_PreloadComponents)
		{
			preloadComponent?.StopPreload();
		}
		m_PreloadComponents.Clear();
		m_StartPreloadTime = -1f;
		m_IsTimeout = false;
		m_IsCompletionLogged = false;
	}
}
