using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldTimelineBehavior : MonoBehaviour
{
	[SerializeField]
	private List<WorldTimelineHandler> m_TimelineHandlers = new List<WorldTimelineHandler>();

	private Dictionary<string, WorldTimelineHandler> m_Name2Handler = new Dictionary<string, WorldTimelineHandler>();

	private int m_PlayingTimelineCount;

	public void CollectPlayableDirectors()
	{
		PlayableDirector[] componentsInChildren = GetComponentsInChildren<PlayableDirector>(includeInactive: true);
		foreach (PlayableDirector playableDirector in componentsInChildren)
		{
			if (playableDirector.name.StartsWith("["))
			{
				WorldTimelineHandler worldTimelineHandler = new WorldTimelineHandler();
				worldTimelineHandler.Bind(playableDirector);
				m_TimelineHandlers.Add(worldTimelineHandler);
			}
		}
	}

	public void Init()
	{
		m_Name2Handler.Clear();
		m_PlayingTimelineCount = 0;
		for (int i = 0; i < m_TimelineHandlers.Count; i++)
		{
			WorldTimelineHandler worldTimelineHandler = m_TimelineHandlers.get_Item(i);
			worldTimelineHandler.PlayingStateChanged -= RefreshPlayingTimelineCount;
			worldTimelineHandler.PlayingStateChanged += RefreshPlayingTimelineCount;
			if (!worldTimelineHandler.Init())
			{
				MJLog.LogError("{0}第{1}个TimelineHandler初始化失败", gameObject.name, i);
			}
			m_Name2Handler.Add(worldTimelineHandler.Name, worldTimelineHandler);
		}
		RefreshPlayingTimelineCount();
	}

	public void Reset()
	{
		m_Name2Handler.Clear();
		for (int i = 0; i < m_TimelineHandlers.Count; i++)
		{
			m_TimelineHandlers.get_Item(i).Reset();
		}
		m_PlayingTimelineCount = 0;
	}

	public void Tick(float deltaTime)
	{
		for (int i = 0; i < m_TimelineHandlers.Count; i++)
		{
			m_TimelineHandlers.get_Item(i).Tick(deltaTime);
		}
	}

	public bool HasPlayingTimeline()
	{
		return m_PlayingTimelineCount > 0;
	}

	public WorldTimelineHandler GetTimelineHandler(string timelineName)
	{
		if (m_Name2Handler.TryGetValue(timelineName, out var value))
		{
			return value;
		}
		if (string.IsNullOrEmpty(timelineName) && m_TimelineHandlers.Count > 0)
		{
			return m_TimelineHandlers.get_Item(0);
		}
		return null;
	}

	private void OnEnable()
	{
		for (int i = 0; i < m_TimelineHandlers.Count; i++)
		{
			m_TimelineHandlers.get_Item(i).RefreshTimeline(isJump: true);
		}
		RefreshPlayingTimelineCount();
	}

	private void OnDisable()
	{
		m_PlayingTimelineCount = 0;
	}

	private void RefreshPlayingTimelineCount()
	{
		m_PlayingTimelineCount = 0;
		for (int i = 0; i < m_TimelineHandlers.Count; i++)
		{
			if (m_TimelineHandlers.get_Item(i).IsPlayingAndActive)
			{
				m_PlayingTimelineCount++;
			}
		}
	}
}
