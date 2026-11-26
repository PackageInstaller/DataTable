using System;
using Azur.Gameplay.Core.Event;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.Azur;

[RequireComponent(typeof(PlayableDirector))]
public class WorldItemTimelineBehaviour : WorldItemBehaviourBaseV2<WorldItemTimelineState>
{
	private struct ItemPlayerEventBinding(string stateName, EWorldItemPlayerEventType eventType, IEventDispatcher<EWorldItemPlayerEventType>.Listener callback)
	{
		public string stateName = stateName;

		public EWorldItemPlayerEventType eventType = eventType;

		public IEventDispatcher<EWorldItemPlayerEventType>.Listener callback = callback;
	}

	[SerializeField]
	private PlayableDirector m_PlayableDirector;

	[SerializeField]
	[Range(0f, 1f)]
	private float m_InitNormalizedTime;

	private DirectorWrapMode m_WrapMode;

	private bool m_IsTimelinePlaying;

	private string m_LastTimelinePlayingState = string.Empty;

	private bool m_IsLoopMode;

	private int m_LoopCounter;

	private int m_MaxLoopCount;

	public PlayableDirector PlayableDirector => m_PlayableDirector;

	public override void Init(WorldItemDataAggregate dataAggregate)
	{
		base.Init(dataAggregate);
		BindPlayableDirector(offline: false, evaluateImmediately: false);
	}

	public override void Dispose()
	{
		m_EndTime = 0f;
		m_PassTime = 0f;
		ClearData();
		base.Dispose();
	}

	protected override void OnTick(float deltaTime)
	{
		if ((bool)m_PlayableDirector && m_PlayableDirector.isActiveAndEnabled)
		{
			if (m_Duration <= 0f)
			{
				m_Duration = Math.Max(0f, (float)m_PlayableDirector.duration - 1E-06f);
			}
			if (!(m_Duration <= 0f))
			{
				m_PassTime += deltaTime;
				RefreshTimeline();
			}
		}
	}

	public override void Pause()
	{
		m_IsPlaying = false;
		m_IsTimelinePlaying = false;
	}

	public override void Resume()
	{
		if ((bool)m_PlayableDirector)
		{
			m_IsPlaying = true;
			m_IsTimelinePlaying = true;
			m_LastTimelinePlayingState = m_CurrentPerformName;
			if (m_PlayableDirector.state != PlayState.Playing)
			{
				m_PlayableDirector.Play();
			}
		}
	}

	protected override void OnPlay(WorldItemTimelineState state)
	{
		_ = m_LastTimelinePlayingState;
		m_EndTime = 0f;
		if ((bool)m_PlayableDirector)
		{
			m_Duration = Math.Max(0f, (float)m_PlayableDirector.duration - 1E-06f);
			m_WrapMode = m_PlayableDirector.extrapolationMode;
		}
		else
		{
			m_Duration = 0f;
			m_WrapMode = DirectorWrapMode.Hold;
		}
		if (state.directlySample)
		{
			m_IsPlaying = false;
			m_IsTimelinePlaying = false;
			m_LastTimelinePlayingState = string.Empty;
			SetSpeed(0f);
			m_PassTime = NormalizeRatio(state.sampleTimeRatio) * m_Duration;
			RefreshTimeline(isJump: true);
			return;
		}
		if (state.startFromCurrentNormalizedTime)
		{
			if (m_PlayableDirector != null)
			{
				m_PassTime = Mathf.Clamp((float)m_PlayableDirector.time, 0f, m_Duration);
			}
			else
			{
				m_PassTime = 0f;
			}
		}
		else
		{
			m_PassTime = NormalizeRatio(state.startPlayTimeRatio) * m_Duration;
		}
		SetSpeed(state.isForwardPlay ? 1f : (-1f));
		m_IsLoopMode = state.isLoop;
		m_LoopCounter = 0;
		m_MaxLoopCount = (state.isLoop ? state.loopCount : 0);
		m_WrapMode = (state.isLoop ? DirectorWrapMode.Loop : DirectorWrapMode.Hold);
		if (m_PlayableDirector != null)
		{
			m_PlayableDirector.extrapolationMode = m_WrapMode;
		}
		m_IsPlaying = true;
		m_IsTimelinePlaying = true;
		m_LastTimelinePlayingState = m_CurrentPerformName;
		if (m_PlayableDirector != null && m_PlayableDirector.state != PlayState.Playing)
		{
			m_PlayableDirector.Play();
		}
		RefreshTimeline(isJump: true);
	}

	protected override void OnStop(string stateName)
	{
		m_IsTimelinePlaying = false;
		m_LastTimelinePlayingState = string.Empty;
		m_EndTime = 0f;
		m_IsLoopMode = false;
		m_LoopCounter = 0;
		m_MaxLoopCount = 0;
	}

	private void ClearData()
	{
		m_IsPlaying = false;
		m_IsTimelinePlaying = false;
		m_LastTimelinePlayingState = string.Empty;
		m_CurrentPerformName = string.Empty;
		m_IsLoopMode = false;
		m_LoopCounter = 0;
		m_MaxLoopCount = 0;
	}

	public override void StopAll()
	{
		ClearData();
		RefreshTimeline(isJump: true);
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (TryGetPerform(performName, out var perform))
		{
			m_CurrentPerformName = perform.performanceName;
			m_Duration = Math.Max(0f, (float)m_PlayableDirector.duration - 1E-06f);
			m_WrapMode = m_PlayableDirector.extrapolationMode;
			m_EndTime = 0f;
			float num = NormalizeRatio(normalizedTime);
			if (perform.directlySample)
			{
				num = perform.sampleTimeRatio;
			}
			else if (!perform.isForwardPlay)
			{
				num = 1f - num;
			}
			m_PassTime = num * m_Duration;
			RefreshTimeline(isJump: true);
		}
	}

	private void BindPlayableDirector(bool offline = true, bool evaluateImmediately = true)
	{
		m_PlayableDirector = GetComponent<PlayableDirector>();
		if (!m_PlayableDirector || offline)
		{
			return;
		}
		m_PlayableDirector.timeUpdateMode = DirectorUpdateMode.Manual;
		float num = Math.Max(0f, (float)m_PlayableDirector.duration - 1E-06f);
		if (!(num <= 0f))
		{
			m_Duration = num;
			m_WrapMode = m_PlayableDirector.extrapolationMode;
			m_PassTime = NormalizeRatio(m_InitNormalizedTime) * m_Duration;
			m_PlayableDirector.time = m_PassTime;
			if (evaluateImmediately)
			{
				m_PlayableDirector.Evaluate();
			}
		}
	}

	private void RefreshTimeline(bool isJump = false)
	{
		if (!m_PlayableDirector || !m_PlayableDirector.isActiveAndEnabled || m_Duration <= 0f)
		{
			return;
		}
		if (m_WrapMode == DirectorWrapMode.Loop)
		{
			if (m_IsLoopMode && m_IsPlaying && ((m_Speed > 0f && m_PassTime >= m_Duration) || (m_Speed < 0f && m_PassTime <= 0f)))
			{
				m_LoopCounter++;
				if (m_MaxLoopCount > 0 && m_LoopCounter >= m_MaxLoopCount)
				{
					m_PassTime = ((m_Speed > 0f) ? m_Duration : 0f);
					m_IsPlaying = false;
					m_IsTimelinePlaying = false;
					m_LastTimelinePlayingState = string.Empty;
					m_PlayableDirector.time = m_PassTime;
					m_PlayableDirector.Evaluate();
					return;
				}
			}
			m_PassTime %= m_Duration;
			if (m_PassTime < 0f)
			{
				m_PassTime += m_Duration;
			}
		}
		else if (m_WrapMode == DirectorWrapMode.Hold || m_WrapMode == DirectorWrapMode.None)
		{
			if (m_IsPlaying && ((m_Speed > 0f && m_PassTime >= m_Duration) || (m_Speed < 0f && m_PassTime <= 0f) || (m_EndTime > 0f && m_PassTime >= m_EndTime)))
			{
				m_IsPlaying = false;
				m_IsTimelinePlaying = false;
				m_LastTimelinePlayingState = string.Empty;
			}
			m_PassTime = Mathf.Clamp(m_PassTime, 0f, m_Duration);
		}
		m_PlayableDirector.time = m_PassTime;
		m_PlayableDirector.Evaluate();
		if (m_WrapMode == DirectorWrapMode.None && Mathf.Abs(m_PassTime - m_Duration) < 0.0001f)
		{
			m_PlayableDirector.Pause();
		}
	}

	private static float NormalizeRatio(float normalizedTime)
	{
		return Mathf.Clamp01(normalizedTime);
	}
}
