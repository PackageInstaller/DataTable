using System;
using System.Collections.Generic;
using Lens.Framework.Extension;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class WorldTimelineHandler
{
	[SerializeField]
	private PlayableDirector m_PlayableDirector;

	private DirectorWrapMode m_WrapMode;

	private float m_Speed = 1f;

	private double m_PassTime;

	private double m_Duration;

	private double m_EndTime;

	private Action m_PlayEndCallback;

	private TimelineEventHelper m_TimelineEventHelper;

	private List<AkTimelineEventTrack> m_AkTimelineEventTracks = new List<AkTimelineEventTrack>();

	public string Name { get; private set; }

	public bool IsPlaying { get; private set; }

	public bool IsActive => m_PlayableDirector.isActiveAndEnabled;

	public bool IsPlayingAndActive
	{
		get
		{
			if (IsPlaying)
			{
				return IsActive;
			}
			return false;
		}
	}

	public PlayableDirector PlayableDirector => m_PlayableDirector;

	public double TimelineDuration
	{
		get
		{
			if (!(m_PlayableDirector == null))
			{
				return m_PlayableDirector.duration;
			}
			return 0.0;
		}
		private set
		{
		}
	}

	public event Action<string> OnTimelineEvent;

	public event Action OnTimelineFinish;

	public event Action PlayingStateChanged;

	public void Bind(PlayableDirector playableDirector)
	{
		m_PlayableDirector = playableDirector;
		m_PlayableDirector.timeUpdateMode = DirectorUpdateMode.Manual;
		m_PlayableDirector.Play();
		m_AkTimelineEventTracks.Clear();
		TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
		if (!timelineAsset)
		{
			return;
		}
		foreach (PlayableBinding output in timelineAsset.outputs)
		{
			if (output.sourceObject is AkTimelineEventTrack { muted: false } akTimelineEventTrack)
			{
				m_AkTimelineEventTracks.Add(akTimelineEventTrack);
			}
		}
	}

	public bool Init()
	{
		if (!m_PlayableDirector)
		{
			return false;
		}
		m_Speed = 1f;
		m_PassTime = 0.0;
		m_Duration = m_PlayableDirector.duration - 9.999999974752427E-07;
		m_WrapMode = m_PlayableDirector.extrapolationMode;
		Name = m_PlayableDirector.name;
		SetPlaying(m_PlayableDirector.playOnAwake);
		m_TimelineEventHelper = m_PlayableDirector.gameObject.GetOrAddComponent<TimelineEventHelper>();
		m_TimelineEventHelper.ClearAllEvent();
		m_TimelineEventHelper.RegisterEventStart(OnTimelineEventStart);
		return true;
	}

	public void Tick(float deltaTime)
	{
		if (IsPlaying && IsActive)
		{
			m_PassTime += deltaTime * m_Speed;
			RefreshTimeline();
		}
	}

	public void RefreshTimeline(bool isJump = false)
	{
		if (!IsActive)
		{
			return;
		}
		if (m_WrapMode == DirectorWrapMode.Loop)
		{
			m_PassTime %= m_Duration;
		}
		else if (m_WrapMode == DirectorWrapMode.Hold || m_WrapMode == DirectorWrapMode.None)
		{
			if (IsPlaying && ((m_Speed > 0f && m_PassTime >= m_Duration) || (m_Speed < 0f && m_PassTime <= 0.0) || (m_EndTime != 0.0 && m_PassTime >= m_EndTime)))
			{
				SetPlaying(isPlaying: false);
				OnTimelineFinish?.Invoke();
			}
			m_PassTime = Mathf.Clamp((float)m_PassTime, 0f, (float)m_Duration);
		}
		m_PlayableDirector.time = m_PassTime;
		m_PlayableDirector.Evaluate();
		if (m_WrapMode == DirectorWrapMode.None && Mathf.Abs((float)(m_PassTime - m_Duration)) < 0.0001f)
		{
			m_PlayableDirector.Pause();
		}
	}

	public void SetTimeEndRatio(float ratio)
	{
		m_EndTime = (double)ratio * m_Duration;
	}

	public void SetTimeByRatio(float ratio)
	{
		m_PassTime = (double)ratio * m_Duration;
		RefreshTimeline(isJump: true);
	}

	public void SetTimeBySecond(float second)
	{
		m_PassTime = second;
		RefreshTimeline(isJump: true);
	}

	public void SetTimeEndBySecond(float second)
	{
		m_EndTime = second;
	}

	public void SetSpeed(float speed)
	{
		m_Speed = speed;
	}

	public void SetDirectorUpdateMode(DirectorUpdateMode mode)
	{
		if ((bool)m_PlayableDirector)
		{
			m_PlayableDirector.timeUpdateMode = mode;
		}
	}

	public void RestoreManualMode()
	{
		if ((bool)m_PlayableDirector)
		{
			m_PlayableDirector.timeUpdateMode = DirectorUpdateMode.Manual;
		}
	}

	public void Play()
	{
		SetPlaying(isPlaying: true);
		if (m_PlayableDirector.state != PlayState.Playing)
		{
			m_PlayableDirector.Play();
		}
	}

	public void Stop()
	{
		SetPlaying(isPlaying: false);
	}

	public void Reset()
	{
		m_EndTime = 0.0;
		m_PassTime = 0.0;
		SetPlaying(isPlaying: false);
		OnTimelineEvent = null;
		OnTimelineFinish = null;
		if ((bool)m_TimelineEventHelper)
		{
			m_TimelineEventHelper.ClearAllEvent();
		}
	}

	public void CancleTimelineEvent()
	{
		OnTimelineFinish = null;
		OnTimelineEvent = null;
	}

	private void OnTimelineEventStart(string eventName)
	{
		OnTimelineEvent?.Invoke(eventName);
	}

	private void SetPlaying(bool isPlaying)
	{
		if (IsPlaying != isPlaying)
		{
			IsPlaying = isPlaying;
			PlayingStateChanged?.Invoke();
		}
	}
}
