using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemTriggerEventTrackMixer : PlayableBehaviour
{
	private const float kUnsetTime = float.MaxValue;

	private const float kEpsilon = 0.0001f;

	private readonly List<TimelineClip> m_OrderedClips = new List<TimelineClip>();

	private float m_LastTrackTime = float.MaxValue;

	private bool m_IsClipCacheBuilt;

	public TrackAsset track;

	public override void ProcessFrame(UnityEngine.Playables.Playable playable, FrameData info, object playerData)
	{
		CacheClipsIfNeed();
		float num = (float)playable.GetTime();
		if (!info.seekOccurred || m_OrderedClips.Count == 0)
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
			if (timelineClip != null && !((double)num2 >= timelineClip.start - 9.999999747378752E-05) && !((double)num <= timelineClip.start + 9.999999747378752E-05))
			{
				UnityEngine.Playables.Playable input = playable.GetInput(i);
				if (input.IsValid() && !(input.GetPlayableType() != typeof(WorldItemTriggerEventBehaviour)))
				{
					((ScriptPlayable<WorldItemTriggerEventBehaviour>)input).GetBehaviour()?.TriggerIfSkipped(playerData);
				}
			}
		}
		m_LastTrackTime = num;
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
