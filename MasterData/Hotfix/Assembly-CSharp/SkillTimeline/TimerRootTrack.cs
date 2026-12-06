using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace SkillTimeline;

[HideInMenu]
[TrackClipType(typeof(TimerRootPlayableAssets))]
public class TimerRootTrack : TrackAsset
{
	protected override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject LLJMDMEOLKJ, TimelineClip LPGLJLFKGKP)
	{
		if (m_Clips.Count > 0)
		{
			locked = false;
		}
		SkillTimelineBehaviour component = LLJMDMEOLKJ.GetComponent<SkillTimelineBehaviour>();
		if (component != null)
		{
			component.OPHEHCEIELM(LPGLJLFKGKP);
			if (!Application.isPlaying)
			{
				TimerRootPlayableAssets timerRootPlayableAssets = (TimerRootPlayableAssets)LPGLJLFKGKP.asset;
				TimelineAsset timelineAsset = component.EPMGGJIIBHF.playableAsset as TimelineAsset;
				if (timelineAsset != null)
				{
					double val = (double)timerRootPlayableAssets.minDuration / timelineAsset.editorSettings.frameRate;
					LPGLJLFKGKP.start = 0.0;
					LPGLJLFKGKP.duration = Math.Max(component.EPMGGJIIBHF.duration, val);
				}
			}
		}
		return base.CreatePlayable(AGPJGJBJACB, LLJMDMEOLKJ, LPGLJLFKGKP);
	}
}
