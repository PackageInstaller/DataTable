using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace SkillTimeline;

[HideInMenu]
public abstract class TimerRootAssets : PlayableAsset, PGFLAAMLIDN
{
	public TrackAsset Track { get; set; }

	public TimelineClip Clip { get; set; }

	public virtual void GCOIBHGFMOC()
	{
	}

	public bool DABMJBLFMIA(PGFLAAMLIDN FAGMGGJEEDO)
	{
		return this == FAGMGGJEEDO;
	}

	protected abstract Playable PBCFINABGEM(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF);

	public virtual void FODOAEPIDOF()
	{
	}

	protected TimerRootAssets()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public virtual void PDEKAOKKENF()
	{
	}

	public virtual double IFLHMKCLFLB(double GAOCHIINDPA)
	{
		return duration;
	}

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		Playable playable = PBCFINABGEM(AGPJGJBJACB, AGFOOEIJDHF);
		TimelineAsset timelineAsset = (TimelineAsset)AGFOOEIJDHF.GetComponent<PlayableDirector>().playableAsset;
		if (timelineAsset == null)
		{
			return playable;
		}
		TimerRootTrack outputTrack = timelineAsset.GetOutputTrack<TimerRootTrack>();
		if (outputTrack == null)
		{
			TimelineClip timelineClip = timelineAsset.CreateTrack<TimerRootTrack>().CreateDefaultClip();
			((TimerRootPlayableAssets)timelineClip.asset).CreatePlayable(AGPJGJBJACB, AGFOOEIJDHF);
			timelineClip.duration = timelineAsset.duration;
		}
		else if (!Application.isPlaying)
		{
			TimelineClip timelineClip = outputTrack.GetClips(0);
			TimerRootPlayableAssets timerRootPlayableAssets = (TimerRootPlayableAssets)timelineClip.asset;
			if (timelineAsset.durationMode == TimelineAsset.DurationMode.FixedLength)
			{
				timelineClip.duration = timelineAsset.duration;
			}
			else
			{
				timelineClip.duration = (double)timerRootPlayableAssets.minDuration / timelineAsset.editorSettings.frameRate;
				timelineClip.start = 0.0;
				foreach (TrackAsset outputTrack2 in timelineAsset.GetOutputTracks())
				{
					if (outputTrack2.muted)
					{
						continue;
					}
					foreach (TimelineClip clip in outputTrack2.GetClips())
					{
						if (clip.end > timelineClip.duration)
						{
							timelineClip.duration = clip.end;
						}
					}
				}
				if (timelineClip.duration < 0.009999999776482582)
				{
					timelineClip.duration = 2.0;
				}
			}
		}
		BOKIHGAIAGG component = AGFOOEIJDHF.GetComponent<BOKIHGAIAGG>();
		if (component != null)
		{
			((ScriptPlayable<LDKCICAHGAK>)playable).GetBehaviour().AJDJGIBPJBJ(component, this);
			timelineAsset.SortTrackByType<TimerRootTrack>();
			return playable;
		}
		throw new Exception(string.Format("{0}节点上找不到实现了{1}接口的脚本", AGFOOEIJDHF, "ISkillTimelineInstance"));
	}
}
