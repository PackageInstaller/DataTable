using System;
using System.Collections.Generic;
using Tantawowa.TimelineEvents;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace BlackJack.ProjectU.UI;

[RequireComponent(typeof(PlayableDirector))]
public class RewindTimelineController : MonoBehaviour
{
	private List<TrackAsset> m_needMuteTracks = new List<TrackAsset>();

	private List<TimelineClip> m_logicClips = new List<TimelineClip>();

	private double m_longestTime;

	private double m_targetTime;

	private Action m_playEndCallBack;

	public PlayableDirector m_playableDirector;

	public bool IsPlaying
	{
		get
		{
			if (null != m_playableDirector)
			{
				return m_playableDirector.state == PlayState.Playing;
			}
			return false;
		}
	}

	public static RewindTimelineController CreateController(Transform _1)
	{
		RewindTimelineController rewindTimelineController = _1.GetComponent<RewindTimelineController>();
		if (rewindTimelineController == null)
		{
			rewindTimelineController = _1.gameObject.AddComponent<RewindTimelineController>();
		}
		return rewindTimelineController;
	}

	public void ResetMuteAsset()
	{
		ChangeNeedMuteAssetTo(false, true);
	}

	public void InitTimelineController(string _1, string _1)
	{
		if (null == m_playableDirector)
		{
			m_playableDirector = GetComponent<PlayableDirector>();
		}
		if (!(m_playableDirector == null))
		{
			m_playableDirector.playOnAwake = false;
			m_playableDirector.Pause();
			InitLogicClipInfo(_1);
			InitNeedMuteTracks(_1);
		}
	}

	public void SetTimelineToLogicClipIndex(int _1, string _1)
	{
		TimelineClip logicClipByIndex = GetLogicClipByIndex(_1, _1);
		if (logicClipByIndex == null)
		{
			Debug.LogErrorFormat("RewindTimelineController SetTimelineToLogicClipIndex error: {0} {1}", _1, _1);
		}
		else
		{
			PauseTimelineToTimeImm(logicClipByIndex);
		}
	}

	public bool PlayTimelineBetweenClip(int _1, string _1, int _1, string _1, Action _1)
	{
		TimelineClip logicClipByIndex = GetLogicClipByIndex(_1, _1);
		TimelineClip logicClipByIndex2 = GetLogicClipByIndex(_1, _1);
		if (logicClipByIndex == null || logicClipByIndex2 == null)
		{
			Debug.LogErrorFormat("RewindTimelineController PlayTimelineBetweenScene error: {0} {1} -> {2} {3}", _1, _1, _1, _1);
			_1?.Invoke();
			return false;
		}
		if (logicClipByIndex.LogicEndTime() >= logicClipByIndex2.LogicEndTime() || m_playableDirector.time >= logicClipByIndex2.LogicEndTime())
		{
			PauseTimelineToTimeImm(logicClipByIndex2);
			_1?.Invoke();
			return false;
		}
		ChangeNeedMuteAssetTo(false, false);
		if (m_playableDirector.time < logicClipByIndex.LogicEndTime())
		{
			ForceEvaluateTimelineToTime(logicClipByIndex.LogicEndTime());
		}
		m_playEndCallBack = _1;
		m_targetTime = logicClipByIndex2.LogicEndTime();
		m_playableDirector.Play();
		return true;
	}

	public TimelineClip GetLogicClipByIndex(int _1, string _1)
	{
		if (_1 < 0 || _1 >= m_logicClips.Count)
		{
			return null;
		}
		int num = 0;
		for (int i = 0; i < m_logicClips.Count; i++)
		{
			TimelineClip timelineClip = m_logicClips.get_Item(i);
			if (string.IsNullOrEmpty(_1) && i == _1)
			{
				return timelineClip;
			}
			if (string.Equals(timelineClip.displayName, _1, StringComparison.OrdinalIgnoreCase))
			{
				if (num == _1)
				{
					return timelineClip;
				}
				num++;
			}
		}
		return null;
	}

	private void InitNeedMuteTracks(string _1)
	{
		m_needMuteTracks.Clear();
		bool flag = false;
		foreach (TrackAsset outputTrack in (m_playableDirector.playableAsset as TimelineAsset).GetOutputTracks())
		{
			if (!outputTrack.muted)
			{
				GroupTrack groupTrack = outputTrack.GetGroup();
				bool flag2 = null != groupTrack && string.Equals(groupTrack.name, _1, StringComparison.OrdinalIgnoreCase);
				flag |= flag2;
				if (!flag2)
				{
					m_needMuteTracks.Add(outputTrack);
				}
			}
		}
		if (!flag)
		{
			m_needMuteTracks.Clear();
		}
	}

	private void InitLogicClipInfo(string _1)
	{
		m_logicClips.Clear();
		foreach (TrackAsset outputTrack in (m_playableDirector.playableAsset as TimelineAsset).GetOutputTracks())
		{
			GroupTrack groupTrack = outputTrack.GetGroup();
			if (null != groupTrack && string.Equals(groupTrack.name, _1, StringComparison.OrdinalIgnoreCase) && outputTrack is TimelineEventTrack)
			{
				TimelineEventTrack timelineEventTrack = outputTrack as TimelineEventTrack;
				m_logicClips.AddRange(timelineEventTrack.GetClips());
				m_logicClips.Sort((TimelineClip timelineClip, TimelineClip timelineClip2) => timelineClip.start.CompareTo(timelineClip2.start));
				break;
			}
		}
	}

	private void PauseTimelineToTimeImm(TimelineClip _1)
	{
		double num = _1.LogicEndTime();
		float num2 = Mathf.Max((float)m_longestTime, (float)m_playableDirector.time);
		bool flag = Mathf.Abs(num2 - (float)num) < 0.1f;
		bool flag2 = (double)num2 > num + 0.10000000149011612;
		if (!flag)
		{
			ChangeNeedMuteAssetTo(flag2);
		}
		ForceEvaluateTimelineToTime(num);
		m_longestTime = Mathf.Max((float)m_longestTime, (float)num);
	}

	private void ForceEvaluateTimelineToTime(double _1)
	{
		m_playableDirector.time = _1;
		m_playableDirector.Evaluate();
		m_playableDirector.Pause();
	}

	private void ChangeNeedMuteAssetTo(bool _1, bool _1 = false)
	{
		bool flag = false;
		foreach (TrackAsset needMuteTrack in m_needMuteTracks)
		{
			if (needMuteTrack.muted != _1)
			{
				flag = true;
			}
			needMuteTrack.muted = _1;
		}
		if (flag && !_1)
		{
			m_playableDirector.RebuildGraph();
		}
	}

	private void Update()
	{
		if (IsPlaying && m_playableDirector.time >= m_targetTime)
		{
			ForceEvaluateTimelineToTime(m_targetTime);
			Action playEndCallBack = m_playEndCallBack;
			m_playEndCallBack = null;
			m_longestTime = Mathf.Max((float)m_longestTime, (float)m_playableDirector.time);
			playEndCallBack?.Invoke();
		}
	}
}
