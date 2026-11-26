using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class WorldItemEffectChildActiveTrackMixer : PlayableBehaviour
{
	private const float kUnsetTime = float.MaxValue;

	private const float kEpsilon = 0.0001f;

	private readonly List<TimelineClip> m_OrderedClips = new List<TimelineClip>();

	private float m_LastTrackTime = float.MaxValue;

	private bool m_IsClipCacheBuilt;

	public TrackAsset track;

	public PlayableDirector director;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		CacheClipsIfNeed();
		object playerData2 = ResolveCurrentPlayerData(playerData);
		ProcessActiveClips(playable, info, playerData2);
		CompensateSkippedClips(playable, info, playerData2);
	}

	private void ProcessActiveClips(Playable playable, FrameData info, object playerData)
	{
		if (playerData == null)
		{
			return;
		}
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < inputCount; i++)
		{
			if (!Mathf.Approximately(playable.GetInputWeight(i), 0f))
			{
				Playable input = playable.GetInput(i);
				if (input.IsValid() && !(input.GetPlayableType() != typeof(WorldItemEffectChildActiveBehaviour)))
				{
					((ScriptPlayable<WorldItemEffectChildActiveBehaviour>)input).GetBehaviour()?.ProcessFrameFromTrack(input, info, playerData);
				}
			}
		}
	}

	private void CompensateSkippedClips(Playable playable, FrameData info, object playerData)
	{
		float num = (float)playable.GetTime();
		if (!info.seekOccurred || m_OrderedClips.Count == 0 || playerData == null)
		{
			m_LastTrackTime = num;
			return;
		}
		float num2 = (Mathf.Approximately(m_LastTrackTime, float.MaxValue) ? 0f : m_LastTrackTime);
		if (num <= num2 + 0.0001f)
		{
			m_LastTrackTime = num;
			return;
		}
		int inputCount = playable.GetInputCount();
		for (int i = 0; i < m_OrderedClips.Count && i < inputCount; i++)
		{
			TimelineClip timelineClip = m_OrderedClips.get_Item(i);
			if (timelineClip != null && !(timelineClip.end <= (double)(num2 + 0.0001f)) && !(timelineClip.end > (double)(num + 0.0001f)))
			{
				Playable input = playable.GetInput(i);
				if (input.IsValid() && !(input.GetPlayableType() != typeof(WorldItemEffectChildActiveBehaviour)))
				{
					((ScriptPlayable<WorldItemEffectChildActiveBehaviour>)input).GetBehaviour()?.CompensateToClipEnd(playerData);
				}
			}
		}
		m_LastTrackTime = num;
	}

	private object ResolveCurrentPlayerData(object playerData)
	{
		if ((bool)director && track != null)
		{
			Object genericBinding = director.GetGenericBinding(track);
			if ((bool)genericBinding)
			{
				return genericBinding;
			}
		}
		return playerData;
	}

	private void CacheClipsIfNeed()
	{
		if (m_IsClipCacheBuilt || track == null)
		{
			return;
		}
		m_IsClipCacheBuilt = true;
		m_OrderedClips.Clear();
		foreach (TimelineClip clip in track.GetClips())
		{
			m_OrderedClips.Add(clip);
		}
	}
}
