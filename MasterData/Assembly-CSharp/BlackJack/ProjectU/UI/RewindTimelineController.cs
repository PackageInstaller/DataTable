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

	public static RewindTimelineController CreateController(Transform p1)
	{
		RewindTimelineController rewindTimelineController = p1.GetComponent<RewindTimelineController>();
		if (rewindTimelineController == null)
		{
			rewindTimelineController = p1.gameObject.AddComponent<RewindTimelineController>();
		}
		return rewindTimelineController;
	}

	public void ResetMuteAsset()
	{
		ChangeNeedMuteAssetTo(p1: false, p2: true);
	}

	public void InitTimelineController(string p1, string p2)
	{
		if (null == m_playableDirector)
		{
			m_playableDirector = GetComponent<PlayableDirector>();
		}
		if (!(m_playableDirector == null))
		{
			m_playableDirector.playOnAwake = false;
			m_playableDirector.Pause();
			InitLogicClipInfo(p2);
			InitNeedMuteTracks(p1);
		}
	}

	public void SetTimelineToLogicClipIndex(int p1, string p2)
	{
		TimelineClip logicClipByIndex = GetLogicClipByIndex(p1, p2);
		if (logicClipByIndex == null)
		{
			Debug.LogErrorFormat("RewindTimelineController SetTimelineToLogicClipIndex error: {0} {1}", p1, p2);
		}
		else
		{
			PauseTimelineToTimeImm(logicClipByIndex);
		}
	}

	public bool PlayTimelineBetweenClip(int p1, string p2, int p3, string p4, Action p5)
	{
		TimelineClip logicClipByIndex = GetLogicClipByIndex(p1, p2);
		TimelineClip logicClipByIndex2 = GetLogicClipByIndex(p3, p4);
		if (logicClipByIndex == null || logicClipByIndex2 == null)
		{
			Debug.LogErrorFormat("RewindTimelineController PlayTimelineBetweenScene error: {0} {1} -> {2} {3}", p1, p2, p3, p4);
			p5?.Invoke();
			return false;
		}
		if (logicClipByIndex.LogicEndTime() >= logicClipByIndex2.LogicEndTime() || m_playableDirector.time >= logicClipByIndex2.LogicEndTime())
		{
			PauseTimelineToTimeImm(logicClipByIndex2);
			p5?.Invoke();
			return false;
		}
		ChangeNeedMuteAssetTo(p1: false);
		if (m_playableDirector.time < logicClipByIndex.LogicEndTime())
		{
			ForceEvaluateTimelineToTime(logicClipByIndex.LogicEndTime());
		}
		m_playEndCallBack = p5;
		m_targetTime = logicClipByIndex2.LogicEndTime();
		m_playableDirector.Play();
		return true;
	}

	public TimelineClip GetLogicClipByIndex(int p1, string p2)
	{
		if (p1 < 0 || p1 >= m_logicClips.Count)
		{
			return null;
		}
		int num = 0;
		for (int i = 0; i < m_logicClips.Count; i++)
		{
			TimelineClip timelineClip = m_logicClips.get_Item(i);
			if (string.IsNullOrEmpty(p2) && i == p1)
			{
				return timelineClip;
			}
			if (string.Equals(timelineClip.displayName, p2, StringComparison.OrdinalIgnoreCase))
			{
				if (num == p1)
				{
					return timelineClip;
				}
				num++;
			}
		}
		return null;
	}

	private void InitNeedMuteTracks(string p1)
	{
		m_needMuteTracks.Clear();
		bool flag = false;
		foreach (TrackAsset outputTrack in (m_playableDirector.playableAsset as TimelineAsset).GetOutputTracks())
		{
			if (!outputTrack.muted)
			{
				GroupTrack groupTrack = outputTrack.GetGroup();
				bool flag2 = null != groupTrack && string.Equals(groupTrack.name, p1, StringComparison.OrdinalIgnoreCase);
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

	private void InitLogicClipInfo(string p1)
	{
		m_logicClips.Clear();
		foreach (TrackAsset outputTrack in (m_playableDirector.playableAsset as TimelineAsset).GetOutputTracks())
		{
			GroupTrack groupTrack = outputTrack.GetGroup();
			if (null != groupTrack && string.Equals(groupTrack.name, p1, StringComparison.OrdinalIgnoreCase) && outputTrack is TimelineEventTrack)
			{
				TimelineEventTrack timelineEventTrack = outputTrack as TimelineEventTrack;
				m_logicClips.AddRange(timelineEventTrack.GetClips());
				m_logicClips.Sort((TimelineClip timelineClip, TimelineClip timelineClip2) => timelineClip.start.CompareTo(timelineClip2.start));
				break;
			}
		}
	}

	private void PauseTimelineToTimeImm(TimelineClip p1)
	{
		double num = p1.LogicEndTime();
		float num2 = Mathf.Max((float)m_longestTime, (float)m_playableDirector.time);
		bool flag = Mathf.Abs(num2 - (float)num) < 0.1f;
		bool p2 = (double)num2 > num + 0.10000000149011612;
		if (!flag)
		{
			ChangeNeedMuteAssetTo(p2);
		}
		ForceEvaluateTimelineToTime(num);
		m_longestTime = Mathf.Max((float)m_longestTime, (float)num);
	}

	private void ForceEvaluateTimelineToTime(double p1)
	{
		m_playableDirector.time = p1;
		m_playableDirector.Evaluate();
		m_playableDirector.Pause();
	}

	private void ChangeNeedMuteAssetTo(bool p1, bool p2 = false)
	{
		bool flag = false;
		foreach (TrackAsset needMuteTrack in m_needMuteTracks)
		{
			if (needMuteTrack.muted != p1)
			{
				flag = true;
			}
			needMuteTrack.muted = p1;
		}
		if (flag && !p2)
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
